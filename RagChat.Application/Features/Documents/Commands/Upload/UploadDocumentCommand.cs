using MediatR;
using Microsoft.AspNetCore.Http;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Documents.Commands.Upload;

public record UploadDocumentCommand(Guid WorkspaceId, IFormFile File) : IRequest<Result<Guid>>;