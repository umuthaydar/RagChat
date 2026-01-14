using Microsoft.Extensions.Logging;
using RagChat.Application.Interfaces;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace RagChat.Infrastructure.Services;

public class PdfTextExtractionService : ITextExtractionService
{
    private readonly ILogger<PdfTextExtractionService> _logger;

    public PdfTextExtractionService(ILogger<PdfTextExtractionService> logger)
    {
        _logger = logger;
    }

    public Task<string> ExtractTextAsync(string filePath)
    {
        return Task.Run(() =>
        {
            if (!File.Exists(filePath))
            {
                _logger.LogError("File not found: {FilePath}", filePath);
                throw new FileNotFoundException("File not found.", filePath);
            }

            try
            {
                var sb = new StringBuilder();

                using var pdf = PdfDocument.Open(filePath, new ParsingOptions { ClipPaths = false });

                foreach (var page in pdf.GetPages())
                {
                    var text = ContentOrderTextExtractor.GetText(page, true);

                    if (string.IsNullOrWhiteSpace(text)) continue;

                    var cleanText = SanitizeText(text);

                    sb.Append(cleanText);
                    
                    sb.Append("\n\n"); 
                }

                return sb.ToString().Trim();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting text from PDF: {FilePath}", filePath);
                throw; 
            }
        });
    }

    private string SanitizeText(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        text = text.Replace("\0", "");

        text = text.Replace("-\n", "").Replace("- \n", "");

        return text;
    }
}