using DevClass.Application.Features.Participants.Commands.ApproveJoinRequest;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Participants;

public class ApproveJoinRequestHandlerTests
{
    [Fact]
    public async Task Handle_WhenParticipantIsRejected_ApprovesAndPersists()
    {
        var repository = new FakeRoomParticipantRepository();
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Reject();
        repository.Participants.Add(participant);

        var handler = new ApproveJoinRequestHandler(repository);

        var result = await handler.Handle(
            new ApproveJoinRequestCommand(participant.RoomId, participant.UserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(MembershipStatus.Approved, participant.MembershipStatus);
        Assert.Equal(1, repository.UpdateCalls);
        Assert.NotNull(participant.JoinedAt);
    }
}
