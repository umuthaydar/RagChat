using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NpgsqlTypes;
using RagChat.Domain.Entities;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class DocumentChunkEntityConfiguration : BaseEntityConfiguration<DocumentChunk, Guid>
{
    public override void ConfigureEntity(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("document_chunks", "document");
        
        builder.Property(x => x.Content).IsRequired();

        builder.Property(x => x.Embedding)
            .HasColumnType("vector(768)")
            .IsRequired();

        builder.HasIndex(x => x.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        builder.OwnsOne(c => c.Metadata, metaBuilder =>
        {
            metaBuilder.ToJson();
        });

        builder.Property<NpgsqlTsVector>("SearchVector") 
            .HasComputedColumnSql("to_tsvector('english', \"Content\")", stored: true);

        builder.HasIndex("SearchVector")
            .HasMethod("GIN");

        builder.HasOne(x => x.Document)
            .WithMany(x => x.Chunks)
            .HasForeignKey(x => x.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(c => !c.IsDeleted && !c.Document.IsDeleted);
    }
}