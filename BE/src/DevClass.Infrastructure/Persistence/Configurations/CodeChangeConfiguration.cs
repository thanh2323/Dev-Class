using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class CodeChangeConfiguration : IEntityTypeConfiguration<CodeChange>
{
    public void Configure(EntityTypeBuilder<CodeChange> builder)
    {
        builder.ToTable("code_changes");

        builder.HasKey(cc => cc.Id);

        builder.Property(cc => cc.SessionId)
            .IsRequired();

        builder.Property(cc => cc.WorkspaceUserId)
            .IsRequired();

        builder.Property(cc => cc.ActorUserId)
            .IsRequired();

        builder.Property(cc => cc.ChangeType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(cc => cc.Position)
            .IsRequired();

        builder.Property(cc => cc.Content);

        builder.Property(cc => cc.CreatedAt)
            .IsRequired();

        builder.Property(cc => cc.UpdatedAt);

        builder.Property(cc => cc.IsDeleted)
            .HasDefaultValue(false);

        // Relationships
        builder.HasOne(cc => cc.Session)
            .WithMany(s => s.CodeChanges)
            .HasForeignKey(cc => cc.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cc => cc.WorkspaceUser)
            .WithMany(u => u.WorkspaceCodeChanges)
            .HasForeignKey(cc => cc.WorkspaceUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cc => cc.ActorUser)
            .WithMany(u => u.ActorCodeChanges)
            .HasForeignKey(cc => cc.ActorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
