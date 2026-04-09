using DevClass.Application.Features.Rooms.Commands.CreateRoom;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Rooms;

public class CreateRoomHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_CreatesRoomWithRoomCodeAndMentorMembership()
    {
        var repository = new FakeRoomRepository();
        var handler = new CreateRoomHandler(repository);
        var ownerUserId = Guid.NewGuid();

        var result = await handler.Handle(
            new CreateRoomCommand("DevClass Backend", "CQRS room", ownerUserId, false),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Room);
        Assert.Equal(ownerUserId, result.Room!.OwnerUserId);
        Assert.False(string.IsNullOrWhiteSpace(result.Room.RoomCode));
        Assert.Equal(1, repository.AddCalls);

        var persistedRoom = Assert.Single(repository.Rooms);
        var mentorMembership = Assert.Single(persistedRoom.Participants);
        Assert.Equal(ownerUserId, mentorMembership.UserId);
    }
}
