using DevClass.Application.Features.Participants.Commands.RejectJoinRequest;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.RejectJoinRequest;

public record RejectJoinRequestCommand(Guid RoomId, Guid UserId) : IRequest<RejectJoinRequestResult>;

public class RejectJoinRequestResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }

    public static RejectJoinRequestResult Success() => new() { IsSuccess = true };
    public static RejectJoinRequestResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class RejectJoinRequestHandler : IRequestHandler<RejectJoinRequestCommand, RejectJoinRequestResult>
{
    private readonly IRoomParticipantRepository _repository;

    public RejectJoinRequestHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<RejectJoinRequestResult> Handle(RejectJoinRequestCommand request, CancellationToken ct)
    {
        var participant = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (participant == null)
            return RejectJoinRequestResult.Failure("Participant not found");

        if (participant.MembershipStatus != MembershipStatus.Pending)
            return RejectJoinRequestResult.Failure("Can only reject pending requests");

        participant.MembershipStatus = MembershipStatus.Rejected;
        _repository.Update(participant);

        return RejectJoinRequestResult.Success();
    }
}