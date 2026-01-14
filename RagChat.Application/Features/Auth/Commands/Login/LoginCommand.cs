using System.Text.Json.Serialization;
using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email, 
    string Password,
    
    [property: JsonIgnore] string? IpAddress = null 
) : IRequest<Result<AuthResponse>>;