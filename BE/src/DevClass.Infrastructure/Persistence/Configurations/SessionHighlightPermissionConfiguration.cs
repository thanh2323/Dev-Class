using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class SessionHighlightPermissionConfiguration : IEntityTypeConfiguration<SessionHighlightPermission>
{
    public void Configure(EntityTypeBuilder<SessionHighlightPermission> builder)
    {
        builder.ToTable("session_highlight_permissions");

        builder.HasKey(shp => shp.Id);

        builder.Property(shp => shp.SessionId)
            .IsRequired();

        builder.Property(shp => shp.StudentUserId)
            .IsRequired();

        builder.Property(shp => shp.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(shp => shp.HighlightColor)
            .HasMaxLength(20);

        builder.Property(shp => shp.RequestedAt);

        builder.Property(shp => shp.ApprovedAt);

        builder.Property(shp => shp.CreatedAt)
            .IsRequired();

        builder.Property(shp => shp.UpdatedAt);

        builder.Property(shp => shp.IsDeleted)
            .HasDefaultValue(false);

        // Unique constraint: one permission record per student per session
        builder.HasIndex(shp => new { shp.SessionId, shp.StudentUserId })
            .IsUnique();

        // Relationships
        builder.HasOne(shp => shp.Session)
            .WithMany(s => s.HighlightPermissions)
            .HasForeignKey(shp => shp.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(shp => shp.StudentUser)
            .WithMany(u => u.HighlightPermissions)
            .HasForeignKey(shp => shp.StudentUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
