using Microsoft.AspNetCore.Identity;

namespace RagChat.Domain.Entities.Identity;

public class UserToken : IdentityUserToken<Guid>
{
    public virtual User User { get; set; } = default!;
}
