using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevClass.Infrastructure.Persistence.Configurations;

public class RoomParticipantConfiguration : IEntityTypeConfiguration<RoomParticipant>
{
    public void Configure(EntityTypeBuilder<RoomParticipant> builder)
    {
        builder.ToTable("room_participants");

        builder.HasKey(rp => rp.Id);

        builder.Property(rp => rp.RoomId)
            .IsRequired();

        builder.Property(rp => rp.UserId)
            .IsRequired();

        builder.Property(rp => rp.Role)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(rp => rp.MembershipStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(rp => rp.JoinedAt)
            .IsRequired();

        builder.Property(rp => rp.CreatedAt)
            .IsRequired();

        builder.Property(rp => rp.UpdatedAt);

        builder.Property(rp => rp.IsDeleted)
            .HasDefaultValue(false);

        builder.HasIndex(rp => new { rp.RoomId, rp.UserId })
            .IsUnique();

        builder.HasOne(rp => rp.Room)
            .WithMany(r => r.Participants)
            .HasForeignKey(rp => rp.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rp => rp.User)
            .WithMany(u => u.RoomParticipations)
            .HasForeignKey(rp => rp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}