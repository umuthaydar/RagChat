using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RagChat.Application.Features.Workspaces.Commands.Create;
using RagChat.Application.Features.Workspaces.Commands.Delete;
using RagChat.Application.Features.Workspaces.Commands.Update;
using RagChat.Application.Features.Workspaces.Queries.GetById;
using RagChat.Application.Features.Workspaces.Queries.GetList;
using RagChat.Application.Features.WorkspaceMembers.Commands.Add;
using RagChat.Application.Features.WorkspaceMembers.Commands.UpdateRole;
using RagChat.Application.Features.WorkspaceMembers.Commands.Remove;
using RagChat.Application.Features.WorkspaceMembers.Queries.GetList;

namespace RagChat.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class WorkspacesController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateWorkspaceCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList(
        [FromQuery] GetUserWorkspacesQuery query,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetWorkspaceByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdateWorkspaceCommand command, 
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { Id = id };
        
        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new DeleteWorkspaceCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id}/members")]
    public async Task<IActionResult> AddMember(
        Guid id,
        [FromBody] AddWorkspaceMemberCommand command,
        CancellationToken cancellationToken)
    {
        var finalCommand = command with { WorkspaceId = id };

        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("{id}/members/{userId}")]
    public async Task<IActionResult> UpdateMemberRole(
        Guid id,
        Guid userId,
        [FromBody] UpdateWorkspaceMemberRoleCommand command,
        CancellationToken cancellationToken)
    {
        var finalCommand = command with 
        { 
            WorkspaceId = id, 
            MemberId = userId 
        };

        var result = await Sender.Send(finalCommand, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id}/members/{userId}")]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveWorkspaceMemberCommand(id, userId);
        var result = await Sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id}/members")]
    public async Task<IActionResult> GetMembers(
        Guid id,
        [FromQuery] GetWorkspaceMembersQuery query,
        CancellationToken cancellationToken)
    {
        var finalQuery = query with { WorkspaceId = id };
        
        var result = await Sender.Send(finalQuery, cancellationToken);
        return HandleResult(result);
    }
}