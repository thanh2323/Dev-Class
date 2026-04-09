using DevClass.Application.Features.Participants.Commands.RequestJoinRoom;
using DevClass.Application.Features.Participants.DTOs;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.RequestJoinRoom;

public record RequestJoinRoomCommand(string RoomCode, Guid UserId) : IRequest<RequestJoinRoomResult>;

public class RequestJoinRoomResult
{
    public bool IsSuccess { get; set; }
    public ParticipantDto? Participant { get; set; }
    public string? Error { get; set; }

    public static RequestJoinRoomResult Success(ParticipantDto dto) => new() { IsSuccess = true, Participant = dto };
    public static RequestJoinRoomResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class RequestJoinRoomHandler : IRequestHandler<RequestJoinRoomCommand, RequestJoinRoomResult>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomParticipantRepository _participantRepository;

    public RequestJoinRoomHandler(
        IRoomRepository roomRepository,
        IRoomParticipantRepository participantRepository)
    {
        _roomRepository = roomRepository;
        _participantRepository = participantRepository;
    }

    public async Task<RequestJoinRoomResult> Handle(RequestJoinRoomCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RoomCode))
        {
            return RequestJoinRoomResult.Failure("Room code is required");
        }

        var room = await _roomRepository.GetByCodeAsync(request.RoomCode.Trim().ToUpperInvariant(), ct);
        if (room == null)
        {
            return RequestJoinRoomResult.Failure("Room not found");
        }

        var existing = await _participantRepository.GetByRoomAndUserAsync(room.Id, request.UserId, ct);
        
        if (existing != null)
        {
            if (existing.MembershipStatus == MembershipStatus.Pending)
                return RequestJoinRoomResult.Failure("Already has a pending request");
            if (existing.MembershipStatus == MembershipStatus.Approved)
                return RequestJoinRoomResult.Failure("Already a member");
            if (existing.MembershipStatus == MembershipStatus.Banned)
                return RequestJoinRoomResult.Failure("User is banned from this room");
            if (existing.MembershipStatus == MembershipStatus.Rejected)
                return RequestJoinRoomResult.Failure("Rejected participants must be approved directly by the mentor");
            if (existing.MembershipStatus == MembershipStatus.Kicked)
            {
                existing.ReopenJoinRequest();
                await _participantRepository.UpdateAsync(existing, ct);

                return RequestJoinRoomResult.Success(new ParticipantDto
                {
                    Id = existing.Id,
                    RoomId = existing.RoomId,
                    UserId = existing.UserId,
                    UserName = existing.User?.DisplayName ?? string.Empty,
                    UserEmail = existing.User?.Email ?? string.Empty,
                    Role = existing.Role,
                    MembershipStatus = existing.MembershipStatus,
                    JoinedAt = existing.JoinedAt
                });
            }
        }

        var participant = RoomParticipant.CreateJoinRequest(room.Id, request.UserId);

        await _participantRepository.AddAsync(participant, ct);

        return RequestJoinRoomResult.Success(new ParticipantDto
        {
            Id = participant.Id,
            RoomId = participant.RoomId,
            UserId = participant.UserId,
            UserName = participant.User?.DisplayName ?? string.Empty,
            UserEmail = participant.User?.Email ?? string.Empty,
            Role = participant.Role,
            MembershipStatus = participant.MembershipStatus,
            JoinedAt = participant.JoinedAt
        });
    }
}
