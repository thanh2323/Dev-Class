using DevClass.Application.Features.Participants.Commands.KickParticipant;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Participants;

public class KickParticipantHandlerTests
{
    [Fact]
    public async Task Handle_WhenParticipantIsApproved_KicksAndPersists()
    {
        var repository = new FakeRoomParticipantRepository();
        var participant = RoomParticipant.CreateJoinRequest(Guid.NewGuid(), Guid.NewGuid());
        participant.Approve();
        repository.Participants.Add(participant);

        var handler = new KickParticipantHandler(repository);

        var result = await handler.Handle(
            new KickParticipantCommand(participant.RoomId, participant.UserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(MembershipStatus.Kicked, participant.MembershipStatus);
        Assert.Equal(1, repository.UpdateCalls);
    }
}
