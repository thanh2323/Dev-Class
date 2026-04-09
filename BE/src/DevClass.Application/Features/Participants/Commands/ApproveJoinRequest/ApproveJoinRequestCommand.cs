using DevClass.Application.Features.Participants.Commands.ApproveJoinRequest;
using DevClass.Application.Features.Participants.DTOs;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.ApproveJoinRequest;

public record ApproveJoinRequestCommand(Guid RoomId, Guid UserId) : IRequest<ApproveJoinRequestResult>;

public class ApproveJoinRequestResult
{
    public bool IsSuccess { get; set; }
    public ParticipantDto? Participant { get; set; }
    public string? Error { get; set; }

    public static ApproveJoinRequestResult Success(ParticipantDto dto) => new() { IsSuccess = true, Participant = dto };
    public static ApproveJoinRequestResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class ApproveJoinRequestHandler : IRequestHandler<ApproveJoinRequestCommand, ApproveJoinRequestResult>
{
    private readonly IRoomParticipantRepository _repository;

    public ApproveJoinRequestHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApproveJoinRequestResult> Handle(ApproveJoinRequestCommand request, CancellationToken ct)
    {
        var participant = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (participant == null)
            return ApproveJoinRequestResult.Failure("Participant not found");

        try
        {
            participant.Approve();
        }
        catch (InvalidOperationException ex)
        {
            return ApproveJoinRequestResult.Failure(ex.Message);
        }

        await _repository.UpdateAsync(participant, ct);

        return ApproveJoinRequestResult.Success(new ParticipantDto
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
