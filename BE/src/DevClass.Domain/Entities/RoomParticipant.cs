using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class RoomParticipant : BaseEntity
{


    private RoomParticipant(
        Guid roomId,
        Guid userId,
        ParticipantRole role,
        MembershipStatus membershipStatus,
        DateTime? joinedAt = null)
    {
        if (roomId == Guid.Empty)
        {
            throw new ArgumentException("Room is required", nameof(roomId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User is required", nameof(userId));
        }

        RoomId = roomId;
        UserId = userId;
        Role = role;
        MembershipStatus = membershipStatus;
        JoinedAt = joinedAt;
    }

    public Guid RoomId { get; private set; }
    public Guid UserId { get; private set; }
    public ParticipantRole Role { get; private set; }
    public MembershipStatus MembershipStatus { get; private set; }
    public DateTime? JoinedAt { get; private set; }

    public Room Room { get; private set; } = null!;
    public User User { get; private set; } = null!;

    public static RoomParticipant CreateMentorOwner(Guid roomId, Guid userId)
    {
        return new RoomParticipant(
            roomId,
            userId,
            ParticipantRole.Mentor,
            MembershipStatus.Approved,
            DateTime.UtcNow);
    }

    public static RoomParticipant CreateJoinRequest(Guid roomId, Guid userId)
    {
        return new RoomParticipant(
            roomId,
            userId,
            ParticipantRole.Student,
            MembershipStatus.Pending);
    }

    public void Approve()
    {
        if (MembershipStatus != MembershipStatus.Pending &&
            MembershipStatus != MembershipStatus.Rejected)
        {
            throw new InvalidOperationException("Only pending or rejected participants can be approved");
        }

        MembershipStatus = MembershipStatus.Approved;
        JoinedAt ??= DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (MembershipStatus != MembershipStatus.Pending)
        {
            throw new InvalidOperationException("Only pending participants can be rejected");
        }

        MembershipStatus = MembershipStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Kick()
    {
        if (MembershipStatus != MembershipStatus.Approved)
        {
            throw new InvalidOperationException("Only approved participants can be kicked");
        }

        MembershipStatus = MembershipStatus.Kicked;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Ban()
    {
        if (MembershipStatus == MembershipStatus.Banned)
        {
            throw new InvalidOperationException("Participant is already banned");
        }

        MembershipStatus = MembershipStatus.Banned;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unban()
    {
        if (MembershipStatus != MembershipStatus.Banned)
        {
            throw new InvalidOperationException("Only banned participants can be unbanned");
        }

        MembershipStatus = MembershipStatus.Pending;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReopenJoinRequest()
    {
        if (MembershipStatus != MembershipStatus.Kicked)
        {
            throw new InvalidOperationException("Only kicked participants can request to rejoin directly");
        }

        MembershipStatus = MembershipStatus.Pending;
        UpdatedAt = DateTime.UtcNow;
    }
}
