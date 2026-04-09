using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class CodeStateConfiguration : IEntityTypeConfiguration<CodeState>
{
    public void Configure(EntityTypeBuilder<CodeState> builder)
    {
        builder.ToTable("code_states");

        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.SessionId)
            .IsRequired();

        builder.Property(cs => cs.WorkspaceUserId)
            .IsRequired();

        builder.Property(cs => cs.Language)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(cs => cs.CodeContent)
            .IsRequired();

        builder.Property(cs => cs.LastSyncedFromMentorAt);

        builder.Property(cs => cs.LastUpdatedAt)
            .IsRequired();

        builder.Property(cs => cs.CreatedAt)
            .IsRequired();

        builder.Property(cs => cs.UpdatedAt);

        builder.Property(cs => cs.IsDeleted)
            .HasDefaultValue(false);

        // Unique constraint: one workspace per user per session
        builder.HasIndex(cs => new { cs.SessionId, cs.WorkspaceUserId })
            .IsUnique();

        // Relationships
        builder.HasOne(cs => cs.Session)
            .WithMany(s => s.CodeStates)
            .HasForeignKey(cs => cs.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cs => cs.WorkspaceUser)
            .WithMany(u => u.CodeStates)
            .HasForeignKey(cs => cs.WorkspaceUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
