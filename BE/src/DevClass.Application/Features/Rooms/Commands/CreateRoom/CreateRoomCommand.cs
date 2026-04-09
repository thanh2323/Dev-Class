using DevClass.Application.Features.Rooms.DTOs;

namespace DevClass.Application.Features.Rooms.Commands.CreateRoom;

public record CreateRoomCommand(
    string Title,
    string? Description,
    Guid OwnerUserId,
    bool IsGuestRoom = false
) : MediatR.IRequest<CreateRoomResult>;

public class CreateRoomResult
{
    public bool IsSuccess { get; set; }
    public RoomDto? Room { get; set; }
    public string? Error { get; set; }

    public static CreateRoomResult Success(RoomDto room) => new() { IsSuccess = true, Room = room };
    public static CreateRoomResult Failure(string error) => new() { IsSuccess = false, Error = error };
}
