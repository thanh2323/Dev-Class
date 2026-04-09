using DevClass.Application.Features.Participants.Commands.KickParticipant;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.KickParticipant;

public record KickParticipantCommand(Guid RoomId, Guid UserId) : IRequest<KickParticipantResult>;

public class KickParticipantResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }

    public static KickParticipantResult Success() => new() { IsSuccess = true };
    public static KickParticipantResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class KickParticipantHandler : IRequestHandler<KickParticipantCommand, KickParticipantResult>
{
    private readonly IRoomParticipantRepository _repository;

    public KickParticipantHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<KickParticipantResult> Handle(KickParticipantCommand request, CancellationToken ct)
    {
        var participant = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (participant == null)
            return KickParticipantResult.Failure("Participant not found");

        try
        {
            participant.Kick();
        }
        catch (InvalidOperationException ex)
        {
            return KickParticipantResult.Failure(ex.Message);
        }

        await _repository.UpdateAsync(participant, ct);

        return KickParticipantResult.Success();
    }
}
