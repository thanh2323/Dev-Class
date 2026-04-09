using DevClass.Application.Features.Participants.Commands.UnbanParticipant;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.UnbanParticipant;

public record UnbanParticipantCommand(Guid RoomId, Guid UserId) : IRequest<UnbanParticipantResult>;

public class UnbanParticipantResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }

    public static UnbanParticipantResult Success() => new() { IsSuccess = true };
    public static UnbanParticipantResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class UnbanParticipantHandler : IRequestHandler<UnbanParticipantCommand, UnbanParticipantResult>
{
    private readonly IRoomParticipantRepository _repository;

    public UnbanParticipantHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<UnbanParticipantResult> Handle(UnbanParticipantCommand request, CancellationToken ct)
    {
        var participant = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (participant == null)
            return UnbanParticipantResult.Failure("Participant not found");

        try
        {
            participant.Unban();
        }
        catch (InvalidOperationException ex)
        {
            return UnbanParticipantResult.Failure(ex.Message);
        }

        await _repository.UpdateAsync(participant, ct);

        return UnbanParticipantResult.Success();
    }
}
