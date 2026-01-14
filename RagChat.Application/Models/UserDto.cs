namespace RagChat.Application.Models;

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    DateTimeOffset CreatedAt,
    bool IsActive,
    string Role
);