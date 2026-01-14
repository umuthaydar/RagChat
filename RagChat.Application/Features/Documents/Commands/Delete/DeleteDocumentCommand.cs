using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Documents.Commands.Delete;

public record DeleteDocumentCommand(Guid Id) : IRequest<Result>;
