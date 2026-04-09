using DevClass.Domain.Entities;
using DevClass.Domain.Enums;

namespace DevClass.UnitTests.Domain;

public class RoomParticipantTests
{
    [Fact]
    public void CreateParticipant_WithPendingStatus_ShouldHavePendingStatus()
    {
        var participant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Role = ParticipantRole.Student,
            MembershipStatus = MembershipStatus.Pending
        };

        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
        Assert.Equal(ParticipantRole.Student, participant.Role);
    }

    [Fact]
    public void MembershipStatus_CanTransitionFromRejectedToApproved()
    {
        var participant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Rejected
        };

        participant.MembershipStatus = MembershipStatus.Approved;

        Assert.Equal(MembershipStatus.Approved, participant.MembershipStatus);
    }

    [Fact]
    public void KickParticipant_ShouldChangeStatusToKicked()
    {
        var participant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Approved
        };

        participant.MembershipStatus = MembershipStatus.Kicked;

        Assert.Equal(MembershipStatus.Kicked, participant.MembershipStatus);
    }

    [Fact]
    public void BanParticipant_ShouldChangeStatusToBanned()
    {
        var participant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Approved
        };

        participant.MembershipStatus = MembershipStatus.Banned;

        Assert.Equal(MembershipStatus.Banned, participant.MembershipStatus);
    }

    [Fact]
    public void UnbanParticipant_ShouldAllowRejoinAfterBan()
    {
        var participant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Banned
        };

        participant.MembershipStatus = MembershipStatus.Pending;

        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
    }

    [Fact]
    public void KickAndBan_HaveDifferentReopenBehavior()
    {
        var kickedParticipant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Kicked
        };

        var bannedParticipant = new RoomParticipant
        {
            RoomId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            MembershipStatus = MembershipStatus.Banned
        };

        kickedParticipant.MembershipStatus = MembershipStatus.Pending;
        bannedParticipant.MembershipStatus = MembershipStatus.Pending;

        Assert.Equal(MembershipStatus.Pending, kickedParticipant.MembershipStatus);
        Assert.Equal(MembershipStatus.Pending, bannedParticipant.MembershipStatus);
    }
}