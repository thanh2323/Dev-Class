using DevClass.Application.Features.Rooms.Commands.CreateRoom;
using DevClass.Application.Features.Rooms.DTOs;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Rooms.Commands.CreateRoom;

public class CreateRoomHandler : IRequestHandler<CreateRoomCommand, CreateRoomResult>
{
    private readonly IRoomRepository _roomRepository;

    public CreateRoomHandler(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<CreateRoomResult> Handle(CreateRoomCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return CreateRoomResult.Failure("Title is required");
        }

        var room = new Room
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            HostUserId = request.HostUserId,
            Language = request.Language,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _roomRepository.AddAsync(room, ct);

        var roomDto = new RoomDto
        {
            Id = room.Id,
            Title = room.Title,
            Description = room.Description,
            HostUserId = room.HostUserId,
            Language = room.Language,
            IsActive = room.IsActive,
            CreatedAt = room.CreatedAt
        };

        return CreateRoomResult.Success(roomDto);
    }
}