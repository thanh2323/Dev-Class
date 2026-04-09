using DevClass.Domain.Entities;
using DevClass.Domain.Enums;

namespace DevClass.UnitTests.Domain;

public class RoomParticipantTests
{
    [Fact]
    public void CreateJoinRequest_ShouldStartPendingWithoutJoinedAt()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(ParticipantRole.Student, participant.Role);
        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
        Assert.Null(participant.JoinedAt);
    }

    [Fact]
    public void Approve_FromPending_ShouldSetApprovedAndJoinedAt()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());

        participant.Approve();

        Assert.Equal(MembershipStatus.Approved, participant.MembershipStatus);
        Assert.NotNull(participant.JoinedAt);
    }

    [Fact]
    public void Approve_FromRejected_ShouldBeAllowed()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Reject();

        participant.Approve();

        Assert.Equal(MembershipStatus.Approved, participant.MembershipStatus);
        Assert.NotNull(participant.JoinedAt);
    }

    [Fact]
    public void ReopenJoinRequest_AfterKick_ShouldReturnToPending()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Approve();
        participant.Kick();

        participant.ReopenJoinRequest();

        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
        Assert.NotNull(participant.JoinedAt);
    }

    [Fact]
    public void Unban_AfterBan_ShouldReturnToPending()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Ban();

        participant.Unban();

        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
    }

    [Fact]
    public void ReopenJoinRequest_AfterReject_ShouldThrow()
    {
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Reject();

        Assert.Throws<InvalidOperationException>(() => participant.ReopenJoinRequest());
    }
}
