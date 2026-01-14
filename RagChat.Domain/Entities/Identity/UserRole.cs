using Microsoft.AspNetCore.Identity;

namespace RagChat.Domain.Entities.Identity;

public class UserRole : IdentityUserRole<Guid>
{
    public virtual User User { get; set; } = default!;
    public virtual Role Role { get; set; } = default!;
}
