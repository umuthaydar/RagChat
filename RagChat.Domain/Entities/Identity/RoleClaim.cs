using Microsoft.AspNetCore.Identity;

namespace RagChat.Domain.Entities.Identity;

public class RoleClaim : IdentityRoleClaim<Guid>
{
    public virtual Role Role { get; set; } = default!;
}
