using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RagChat.Domain.Entities;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class ChatMessageEntityConfiguration : BaseEntityConfiguration<ChatMessage, Guid>
{
    public override void ConfigureEntity(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("chat_messages", "chat");

        builder.Property(x => x.Content).IsRequired();

        builder.Property(x => x.Sender)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsMany(m => m.Citations, citationBuilder =>
        {
            citationBuilder.ToJson();
        });

        builder.HasOne(x => x.ChatSession)
            .WithMany(s => s.Messages)
            .HasForeignKey(x => x.ChatSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(m => !m.IsDeleted && !m.ChatSession.IsDeleted);
    }
}