using DevClass.Domain.Entities;
using DevClass.Domain.Enums;

namespace DevClass.UnitTests.Domain;

public class RoomTests
{
    [Fact]
    public void CreateRoom_WithValidData_CreatesApprovedMentorOwner()
    {
        var ownerUserId = Guid.NewGuid();

        var room = new Room(
            "C# Basic Training",
            "Room for backend fundamentals",
            ownerUserId,
            "CSHARP01");

        Assert.NotEqual(Guid.Empty, room.Id);
        Assert.Equal("C# Basic Training", room.Title);
        Assert.Equal("Room for backend fundamentals", room.Description);
        Assert.Equal(ownerUserId, room.OwnerUserId);
        Assert.Equal("CSHARP01", room.RoomCode);
        Assert.False(room.IsGuestRoom);

        var mentorMembership = Assert.Single(room.Participants);
        Assert.Equal(room.Id, mentorMembership.RoomId);
        Assert.Equal(ownerUserId, mentorMembership.UserId);
        Assert.Equal(ParticipantRole.Mentor, mentorMembership.Role);
        Assert.Equal(MembershipStatus.Approved, mentorMembership.MembershipStatus);
        Assert.NotNull(mentorMembership.JoinedAt);
    }

    [Fact]
    public void CreateRoom_WithoutTitle_ShouldThrow()
    {
        var createAction = () => new Room(
            " ",
            null,
            Guid.NewGuid(),
            "ROOM0001");

        Assert.Throws<ArgumentException>(createAction);
    }

    [Fact]
    public void CreateRoom_WithoutOwner_ShouldThrow()
    {
        var createAction = () => new Room(
            "Algorithms",
            null,
            Guid.Empty,
            "ROOM0002");

        Assert.Throws<ArgumentException>(createAction);
    }
}
