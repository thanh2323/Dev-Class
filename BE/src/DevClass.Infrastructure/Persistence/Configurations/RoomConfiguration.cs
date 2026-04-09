using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("rooms");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(r => r.Description)
            .HasMaxLength(1000);

        builder.Property(r => r.HostUserId)
            .IsRequired();

        builder.Property(r => r.Language)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.IsActive)
            .HasDefaultValue(true);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        builder.Property(r => r.IsDeleted)
            .HasDefaultValue(false);

        builder.HasOne(r => r.Host)
            .WithMany(u => u.HostedRooms)
            .HasForeignKey(r => r.HostUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}