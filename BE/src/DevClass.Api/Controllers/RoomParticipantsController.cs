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
[Route("api/[controller]")]
public class RoomParticipantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomParticipantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("join")]
    public async Task<RequestJoinRoomResult> RequestJoin([FromBody] RequestJoinRoomCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("approve")]
    public async Task<ApproveJoinRequestResult> Approve([FromBody] ApproveJoinRequestCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("reject")]
    public async Task<RejectJoinRequestResult> Reject([FromBody] RejectJoinRequestCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("kick")]
    public async Task<KickParticipantResult> Kick([FromBody] KickParticipantCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("ban")]
    public async Task<BanParticipantResult> Ban([FromBody] BanParticipantCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("unban")]
    public async Task<UnbanParticipantResult> Unban([FromBody] UnbanParticipantCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpGet("{roomId:guid}/participants")]
    public async Task<GetParticipantsResult> GetParticipants(Guid roomId)
    {
        return await _mediator.Send(new GetParticipantsQuery(roomId));
    }
}