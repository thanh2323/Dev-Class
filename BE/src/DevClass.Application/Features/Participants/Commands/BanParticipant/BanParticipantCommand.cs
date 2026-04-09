using DevClass.Application.Features.Participants.Commands.BanParticipant;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Commands.BanParticipant;

public record BanParticipantCommand(Guid RoomId, Guid UserId) : IRequest<BanParticipantResult>;

public class BanParticipantResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }

    public static BanParticipantResult Success() => new() { IsSuccess = true };
    public static BanParticipantResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class BanParticipantHandler : IRequestHandler<BanParticipantCommand, BanParticipantResult>
{
    private readonly IRoomParticipantRepository _repository;

    public BanParticipantHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<BanParticipantResult> Handle(BanParticipantCommand request, CancellationToken ct)
    {
        var participant = await _repository.GetByRoomAndUserAsync(request.RoomId, request.UserId, ct);
        
        if (participant == null)
            return BanParticipantResult.Failure("Participant not found");

        try
        {
            participant.Ban();
        }
        catch (InvalidOperationException ex)
        {
            return BanParticipantResult.Failure(ex.Message);
        }

        await _repository.UpdateAsync(participant, ct);

        return BanParticipantResult.Success();
    }
}
