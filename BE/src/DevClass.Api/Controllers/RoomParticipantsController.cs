using DevClass.Application.Features.Participants.Commands.ApproveJoinRequest;
using DevClass.Application.Features.Participants.Commands.BanParticipant;
using DevClass.Application.Features.Participants.Commands.KickParticipant;
using DevClass.Application.Features.Participants.Commands.RejectJoinRequest;
using DevClass.Application.Features.Participants.Commands.RequestJoinRoom;
using DevClass.Application.Features.Participants.Commands.UnbanParticipant;
using DevClass.Application.Features.Participants.Queries.GetParticipants;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DevClass.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomParticipantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomParticipantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("join-requests")]
    public async Task<RequestJoinRoomResult> RequestJoin([FromBody] RequestJoinRoomCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("{roomId:guid}/participants/{userId:guid}/approve")]
    public async Task<ApproveJoinRequestResult> Approve(Guid roomId, Guid userId)
    {
        return await _mediator.Send(new ApproveJoinRequestCommand(roomId, userId));
    }

    [HttpPost("{roomId:guid}/participants/{userId:guid}/reject")]
    public async Task<RejectJoinRequestResult> Reject(Guid roomId, Guid userId)
    {
        return await _mediator.Send(new RejectJoinRequestCommand(roomId, userId));
    }

    [HttpPost("{roomId:guid}/participants/{userId:guid}/kick")]
    public async Task<KickParticipantResult> Kick(Guid roomId, Guid userId)
    {
        return await _mediator.Send(new KickParticipantCommand(roomId, userId));
    }

    [HttpPost("{roomId:guid}/participants/{userId:guid}/ban")]
    public async Task<BanParticipantResult> Ban(Guid roomId, Guid userId)
    {
        return await _mediator.Send(new BanParticipantCommand(roomId, userId));
    }

    [HttpPost("{roomId:guid}/participants/{userId:guid}/unban")]
    public async Task<UnbanParticipantResult> Unban(Guid roomId, Guid userId)
    {
        return await _mediator.Send(new UnbanParticipantCommand(roomId, userId));
    }

    [HttpGet("{roomId:guid}/participants")]
    public async Task<GetParticipantsResult> GetParticipants(Guid roomId)
    {
        return await _mediator.Send(new GetParticipantsQuery(roomId));
    }
}
