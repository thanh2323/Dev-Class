using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class SupportRequestConfiguration : IEntityTypeConfiguration<SupportRequest>
{
    public void Configure(EntityTypeBuilder<SupportRequest> builder)
    {
        builder.ToTable("support_requests");

        builder.HasKey(sr => sr.Id);

        builder.Property(sr => sr.SessionId)
            .IsRequired();

        builder.Property(sr => sr.StudentUserId)
            .IsRequired();

        builder.Property(sr => sr.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(sr => sr.RaisedAt)
            .IsRequired();

        builder.Property(sr => sr.ResolvedAt);

        builder.Property(sr => sr.CreatedAt)
            .IsRequired();

        builder.Property(sr => sr.UpdatedAt);

        builder.Property(sr => sr.IsDeleted)
            .HasDefaultValue(false);

        // Relationships
        builder.HasOne(sr => sr.Session)
            .WithMany(s => s.SupportRequests)
            .HasForeignKey(sr => sr.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sr => sr.StudentUser)
            .WithMany(u => u.SupportRequests)
            .HasForeignKey(sr => sr.StudentUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
