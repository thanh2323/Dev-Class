using DevClass.Application.Features.Rooms.Commands.CreateRoom;
using DevClass.Application.Features.Rooms.DTOs;
using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;
using System.Security.Cryptography;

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

        if (request.OwnerUserId == Guid.Empty)
        {
            return CreateRoomResult.Failure("Owner user id is required");
        }

        var roomCode = await GenerateUniqueRoomCodeAsync(ct);
        var room = new Room(
            request.Title,
            request.Description,
            request.OwnerUserId,
            roomCode,
            request.IsGuestRoom);

        await _roomRepository.AddAsync(room, ct);

        var roomDto = new RoomDto
        {
            Id = room.Id,
            Title = room.Title,
            Description = room.Description,
            OwnerUserId = room.OwnerUserId,
            RoomCode = room.RoomCode,
            IsGuestRoom = room.IsGuestRoom,
            CreatedAt = room.CreatedAt
        };

        return CreateRoomResult.Success(roomDto);
    }

    private async Task<string> GenerateUniqueRoomCodeAsync(CancellationToken ct)
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var buffer = new char[8];
            for (var index = 0; index < buffer.Length; index++)
            {
                buffer[index] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
            }

            var code = new string(buffer);
            if (!await _roomRepository.ExistsByCodeAsync(code, ct))
            {
                return code;
            }
        }

        throw new InvalidOperationException("Unable to generate a unique room code");
    }
}
