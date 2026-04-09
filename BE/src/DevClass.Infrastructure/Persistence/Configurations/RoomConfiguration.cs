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

        builder.Property(r => r.OwnerUserId)
            .IsRequired();

        builder.Property(r => r.RoomCode)
            .IsRequired()
            .HasMaxLength(32);

        builder.HasIndex(r => r.RoomCode)
            .IsUnique();

        builder.Property(r => r.IsGuestRoom)
            .HasDefaultValue(false);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        builder.Property(r => r.IsDeleted)
            .HasDefaultValue(false);

        builder.HasOne(r => r.Owner)
            .WithMany(u => u.OwnedRooms)
            .HasForeignKey(r => r.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
