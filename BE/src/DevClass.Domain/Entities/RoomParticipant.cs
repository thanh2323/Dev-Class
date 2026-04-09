using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class RoomParticipant : BaseEntity
{
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
    public ParticipantRole Role { get; set; }
    public MembershipStatus MembershipStatus { get; set; }
    public DateTime JoinedAt { get; set; }

    public Room Room { get; set; } = null!;
    public User User { get; set; } = null!;
}