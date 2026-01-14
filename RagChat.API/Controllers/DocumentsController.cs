using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Documents.Commands.Delete;
using RagChat.Application.Features.Documents.Commands.Upload;
using RagChat.Application.Features.Documents.Queries.GetList;
using RagChat.Application.Features.Documents.Queries.GetDocumentById;

namespace RagChat.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class DocumentsController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Upload(
        [FromForm] UploadDocumentCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("workspace/{workspaceId}")]
    public async Task<IActionResult> GetList(
        Guid workspaceId, 
        [FromQuery] GetWorkspaceDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        var finalQuery = query with { WorkspaceId = workspaceId };
        var result = await Sender.Send(finalQuery, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var query = new GetDocumentByIdQuery(id);
        var result = await Sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var command = new DeleteDocumentCommand(id);
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}