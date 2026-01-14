using Microsoft.AspNetCore.Identity;

namespace RagChat.Domain.Entities.Identity;

public class UserLogin : IdentityUserLogin<Guid>
{
    public virtual User User { get; set; } = default!;
}
