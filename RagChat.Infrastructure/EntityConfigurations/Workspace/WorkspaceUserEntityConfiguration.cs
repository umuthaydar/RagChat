using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RagChat.Domain.Entities.Workspace;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class WorkspaceUserEntityConfiguration : IEntityTypeConfiguration<WorkspaceUser>
{
    public void Configure(EntityTypeBuilder<WorkspaceUser> builder)
    {
        builder.ToTable("workspace_users", "workspace");

        builder.HasKey(wu => wu.Id);

        builder.HasIndex(wu => new { wu.WorkspaceId, wu.UserId })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false"); 

        builder.Property(wu => wu.Role)
            .HasConversion<string>() 
            .IsRequired();

        builder.HasOne(wu => wu.User)
            .WithMany()
            .HasForeignKey(wu => wu.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(wu => wu.Workspace)
             .WithMany(w => w.Users)
             .HasForeignKey(wu => wu.WorkspaceId)
             .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(wu => 
            !wu.IsDeleted && 
            !wu.User.IsDeleted && 
            !wu.Workspace.IsDeleted
        );
    }
}