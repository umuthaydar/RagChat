using RagChat.Domain.Entities.Identity;
using System.Security.Claims;

namespace RagChat.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IList<string> roles);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}
