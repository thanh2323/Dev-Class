using DevClass.Application.Features.Participants.Commands.RequestJoinRoom;
using DevClass.Application.Features.Participants.DTOs;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.RequestJoinRoom;

public record RequestJoinRoomCommand(Guid RoomId, Guid UserId) : IRequest<RequestJoinRoomResult>;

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
    private readonly IRoomParticipantRepository _repository;

    public RequestJoinRoomHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestJoinRoomResult> Handle(RequestJoinRoomCommand request, CancellationToken ct)
    {
        var existing = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (existing != null)
        {
            if (existing.MembershipStatus == MembershipStatus.Pending)
                return RequestJoinRoomResult.Failure("Already has a pending request");
            if (existing.MembershipStatus == MembershipStatus.Approved)
                return RequestJoinRoomResult.Failure("Already a member");
            if (existing.MembershipStatus == MembershipStatus.Banned)
                return RequestJoinRoomResult.Failure("User is banned from this room");
        }

        var participant = new RoomParticipant
        {
            Id = Guid.NewGuid(),
            RoomId = request.RoomId,
            UserId = request.UserId,
            Role = ParticipantRole.Student,
            MembershipStatus = MembershipStatus.Pending,
            JoinedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(participant, ct);

        return RequestJoinRoomResult.Success(new ParticipantDto
        {
            Id = participant.Id,
            RoomId = participant.RoomId,
            UserId = participant.UserId,
            Role = participant.Role,
            MembershipStatus = participant.MembershipStatus,
            JoinedAt = participant.JoinedAt
        });
    }
}