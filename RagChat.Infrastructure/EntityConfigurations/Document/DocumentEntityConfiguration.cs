using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RagChat.Domain.Entities;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class DocumentEntityConfiguration : BaseEntityConfiguration<Document, Guid>
{
    public override void ConfigureEntity(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents", "document");

        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.FileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.StoragePath).IsRequired();
        builder.Property(x => x.FileSize);

        builder.Property(x => x.DocumentType)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.HasIndex(x => x.WorkspaceId);
        builder.HasIndex(x => x.Status);

        builder.HasMany(x => x.Chunks)
            .WithOne(x => x.Document)
            .HasForeignKey(x => x.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.Workspace)
            .WithMany(w => w.Documents)
            .HasForeignKey(x => x.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(d => !d.IsDeleted && !d.Workspace.IsDeleted);
    }
}