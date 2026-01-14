using Microsoft.Extensions.Logging;
using Pgvector;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Entities;
using RagChat.Domain.Enums;
using System.Text;

namespace RagChat.Infrastructure.Services;

public class DocumentProcessor : IDocumentProcessor
{
    private readonly IReadRepository<Document, Guid> _documentReadRepository;
    private readonly IWriteRepository<Document, Guid> _documentWriteRepository;
    private readonly IWriteRepository<DocumentChunk, Guid> _chunkWriteRepository;
    private readonly ITextExtractionService _textExtractionService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentProcessor> _logger;

    private const int MaxDegreeOfParallelism = 5;

    public DocumentProcessor(
        IReadRepository<Document, Guid> documentReadRepository,
        IWriteRepository<Document, Guid> documentWriteRepository,
        IWriteRepository<DocumentChunk, Guid> chunkWriteRepository,
        ITextExtractionService textExtractionService,
        IEmbeddingService embeddingService,
        IUnitOfWork unitOfWork,
        ILogger<DocumentProcessor> logger)
    {
        _documentReadRepository = documentReadRepository;
        _documentWriteRepository = documentWriteRepository;
        _chunkWriteRepository = chunkWriteRepository;
        _textExtractionService = textExtractionService;
        _embeddingService = embeddingService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> ProcessDocumentAsync(Guid documentId)
    {
        var document = await _documentReadRepository.GetByIdAsync(documentId);
        if (document == null)
        {
            _logger.LogWarning("Document not found: {DocumentId}", documentId);
            return false;
        }

        try
        {
            _logger.LogInformation("Processing document: {DocumentId}", documentId);

            var text = await _textExtractionService.ExtractTextAsync(document.StoragePath);

            if (string.IsNullOrWhiteSpace(text))
            {
                document.Status = DocumentStatus.Failed;
                document.ErrorMessage = "Text could not be extracted or file is empty.";
                await UpdateDocumentStatusAsync(document);

                return false;
            }

            var textChunks = RecursiveTextSplitter(text, 1000, 200);

            var documentChunks = await GenerateEmbeddingsInParallelAsync(textChunks, document.Id);

            foreach (var chunk in documentChunks)
            {
                await _chunkWriteRepository.AddAsync(chunk);
            }

            document.Status = DocumentStatus.Completed;
            document.ErrorMessage = null;

            _documentWriteRepository.Update(document);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Document processed successfully. Total Chunks: {Count}", documentChunks.Count);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing document: {DocumentId}", documentId);

            document.Status = DocumentStatus.Failed;
            document.ErrorMessage = ex.Message;
            await UpdateDocumentStatusAsync(document);

            return false;
        }
    }
    private async Task UpdateDocumentStatusAsync(Document document)
    {
        _documentWriteRepository.Update(document);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<List<DocumentChunk>> GenerateEmbeddingsInParallelAsync(List<string> textChunks, Guid documentId)
    {
        var resultChunks = new List<DocumentChunk>();
        var semaphore = new SemaphoreSlim(MaxDegreeOfParallelism);
        var tasks = new List<Task>();
        int pageIndex = 1;

        var indexedChunks = textChunks.Select((content, index) => new { Content = content, Index = index }).ToList();

        var chunksArray = new DocumentChunk[textChunks.Count];

        foreach (var item in indexedChunks)
        {
            await semaphore.WaitAsync();
            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    var embeddingVector = await _embeddingService.GetEmbeddingAsync(item.Content);

                    chunksArray[item.Index] = new DocumentChunk
                    {
                        DocumentId = documentId,
                        Content = item.Content,
                        PageNumber = pageIndex++,
                        Embedding = new Vector(embeddingVector),
                        TokenCount = item.Content.Length / 4
                    };
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        await Task.WhenAll(tasks);
        return chunksArray.Where(c => c != null).ToList();
    }

    private List<string> RecursiveTextSplitter(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();
        string[] separators = { "\n\n", "\n", " ", "" };

        SplitTextRecursive(text, chunks, chunkSize, overlap, separators, 0);

        return chunks;
    }

    private void SplitTextRecursive(string text, List<string> chunks, int chunkSize, int overlap, string[] separators, int separatorIndex)
    {
        if (text.Length <= chunkSize)
        {
            chunks.Add(text.Trim());
            return;
        }

        if (separatorIndex >= separators.Length)
        {
            for (int i = 0; i < text.Length; i += chunkSize - overlap)
            {
                int length = Math.Min(chunkSize, text.Length - i);
                chunks.Add(text.Substring(i, length));
            }
            return;
        }

        var separator = separators[separatorIndex];
        var splits = string.IsNullOrEmpty(separator)
            ? text.Select(c => c.ToString()).ToArray()
            : text.Split(separator);

        var currentChunk = new StringBuilder();

        foreach (var split in splits)
        {
            if (split.Length > chunkSize)
            {
                if (currentChunk.Length > 0)
                {
                    chunks.Add(currentChunk.ToString().Trim());
                    currentChunk.Clear();
                }

                SplitTextRecursive(split, chunks, chunkSize, overlap, separators, separatorIndex + 1);
                continue;
            }

            var separatorLength = string.IsNullOrEmpty(separator) ? 0 : separator.Length;

            if (currentChunk.Length + split.Length + separatorLength <= chunkSize)
            {
                if (currentChunk.Length > 0 && !string.IsNullOrEmpty(separator))
                {
                    currentChunk.Append(separator);
                }
                currentChunk.Append(split);
            }
            else
            {
                var chunkText = currentChunk.ToString().Trim();
                if (!string.IsNullOrEmpty(chunkText))
                {
                    chunks.Add(chunkText);
                }

                currentChunk.Clear();
                currentChunk.Append(split);
            }
        }

        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString().Trim());
        }
    }
}
