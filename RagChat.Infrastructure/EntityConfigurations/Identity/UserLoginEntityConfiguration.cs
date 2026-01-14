using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class UserLoginEntityConfiguration : IEntityTypeConfiguration<UserLogin>
{
    public void Configure(EntityTypeBuilder<UserLogin> builder)
    {
        builder.ToTable("user_logins", "identity");
        
        builder.HasKey(ul => new { ul.LoginProvider, ul.ProviderKey });
        
        builder.HasOne(ul => ul.User)
            .WithMany(u => u.Logins)
            .HasForeignKey(ul => ul.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(ul => !ul.User.IsDeleted);
    }
}