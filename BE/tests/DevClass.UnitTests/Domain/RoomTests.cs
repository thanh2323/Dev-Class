using DevClass.Domain.Entities;
using DevClass.Domain.Enums;

namespace DevClass.UnitTests.Domain;

public class RoomTests
{
    [Fact]
    public void CreateRoom_WithValidTitle_ShouldSucceed()
    {
        var room = new Room
        {
            Title = "C# Basic Training",
            HostUserId = Guid.NewGuid(),
            Language = "csharp",
            IsActive = true
        };

        Assert.NotEqual(Guid.Empty, room.Id);
        Assert.Equal("C# Basic Training", room.Title);
        Assert.True(room.IsActive);
    }

    [Fact]
    public void CreateRoom_WithoutTitle_ShouldThrow()
    {
        var createAction = () => new Room
        {
            Title = "",
            HostUserId = Guid.NewGuid(),
            Language = "csharp"
        };

        Assert.Throws<ArgumentException>(createAction);
    }

    [Fact]
    public void Room_HasExactlyOneMentorOwner()
    {
        var hostUserId = Guid.NewGuid();
        var room = new Room
        {
            Title = "Test Room",
            HostUserId = hostUserId,
            Language = "javascript"
        };

        Assert.Equal(hostUserId, room.HostUserId);
    }

    [Fact]
    public void Room_CanHaveMultipleParticipants()
    {
        var room = new Room
        {
            Title = "Test Room",
            HostUserId = Guid.NewGuid(),
            Language = "python"
        };

        room.Participants.Add(new RoomParticipant { RoomId = room.Id, UserId = Guid.NewGuid() });
        room.Participants.Add(new RoomParticipant { RoomId = room.Id, UserId = Guid.NewGuid() });

        Assert.Equal(2, room.Participants.Count);
    }
}