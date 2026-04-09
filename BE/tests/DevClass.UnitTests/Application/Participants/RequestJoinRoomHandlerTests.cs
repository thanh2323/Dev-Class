using DevClass.Application.Features.Participants.Commands.RequestJoinRoom;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Participants;

public class RequestJoinRoomHandlerTests
{
    [Fact]
    public async Task Handle_WhenParticipantWasKicked_ReopensPendingRequestInsteadOfCreatingNewParticipant()
    {
        var roomRepository = new FakeRoomRepository();
        var room = new Room("Algorithms", null, Guid.NewGuid(), "ROOMJOIN");
        roomRepository.Rooms.Add(room);

        var participantRepository = new FakeRoomParticipantRepository();
        var participant = RoomParticipant.CreateJoinRequest(room.Id, Guid.NewGuid());
        participant.Approve();
        participant.Kick();
        participantRepository.Participants.Add(participant);

        var handler = new RequestJoinRoomHandler(roomRepository, participantRepository);

        var result = await handler.Handle(
            new RequestJoinRoomCommand("ROOMJOIN", participant.UserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(MembershipStatus.Pending, participant.MembershipStatus);
        Assert.Equal(0, participantRepository.AddCalls);
        Assert.Equal(1, participantRepository.UpdateCalls);
    }

    [Fact]
    public async Task Handle_WhenParticipantWasRejected_ReturnsFailure()
    {
        var roomRepository = new FakeRoomRepository();
        var room = new Room("Data Structures", null, Guid.NewGuid(), "ROOMREJ1");
        roomRepository.Rooms.Add(room);

        var participantRepository = new FakeRoomParticipantRepository();
        var participant = RoomParticipant.CreateJoinRequest(room.Id, Guid.NewGuid());
        participant.Reject();
        participantRepository.Participants.Add(participant);

        var handler = new RequestJoinRoomHandler(roomRepository, participantRepository);

        var result = await handler.Handle(
            new RequestJoinRoomCommand("ROOMREJ1", participant.UserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("Rejected participants must be approved directly by the mentor", result.Error);
        Assert.Equal(0, participantRepository.AddCalls);
        Assert.Equal(0, participantRepository.UpdateCalls);
    }
}
