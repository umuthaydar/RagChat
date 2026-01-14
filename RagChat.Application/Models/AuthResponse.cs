namespace RagChat.Application.Models;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime Expiration,
    Guid UserId,
    string Email,
    string FullName
);
