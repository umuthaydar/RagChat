using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RagChat.Domain.Entities;

namespace RagChat.Infrastructure.Persistence.EntityConfigurations;

public class ChatSessionConfiguration : BaseEntityConfiguration<ChatSession, Guid>
{
    public override void ConfigureEntity(EntityTypeBuilder<ChatSession> builder)
    {
        builder.ToTable("chat_sessions", "chat");

        builder.Property(x => x.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Workspace)
            .WithMany(w => w.ChatSessions)
            .HasForeignKey(x => x.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(s => 
            !s.IsDeleted && 
            !s.User.IsDeleted && 
            !s.Workspace.IsDeleted
        );
    }
}