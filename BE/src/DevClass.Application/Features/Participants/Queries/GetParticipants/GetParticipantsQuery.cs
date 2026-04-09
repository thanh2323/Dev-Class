using DevClass.Application.Features.Participants.DTOs;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Participants.Queries.GetParticipants;

public record GetParticipantsQuery(Guid RoomId) : IRequest<GetParticipantsResult>;

public class GetParticipantsResult
{
    public bool IsSuccess { get; set; }
    public List<ParticipantDto> Participants { get; set; } = new();
    public string? Error { get; set; }

    public static GetParticipantsResult Success(List<ParticipantDto> participants) => new() { IsSuccess = true, Participants = participants };
    public static GetParticipantsResult Failure(string error) => new() { IsSuccess = false, Error = error };
}

public class GetParticipantsHandler : IRequestHandler<GetParticipantsQuery, GetParticipantsResult>
{
    private readonly IRoomParticipantRepository _repository;

    public GetParticipantsHandler(IRoomParticipantRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetParticipantsResult> Handle(GetParticipantsQuery request, CancellationToken ct)
    {
        var participants = await _repository.GetByRoomAsync(request.RoomId, ct);

        var participantDtos = participants.Select(p => new ParticipantDto
        {
            Id = p.Id,
            RoomId = p.RoomId,
            UserId = p.UserId,
            UserName = p.User?.DisplayName ?? string.Empty,
            UserEmail = p.User?.Email ?? string.Empty,
            Role = p.Role,
            MembershipStatus = p.MembershipStatus,
            JoinedAt = p.JoinedAt
        }).ToList();

        return GetParticipantsResult.Success(participantDtos);
    }
}
