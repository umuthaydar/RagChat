using Microsoft.AspNetCore.Identity;

namespace RagChat.Domain.Entities.Identity;

public class UserClaim : IdentityUserClaim<Guid>
{
    public virtual User User { get; set; } = default!;
}
