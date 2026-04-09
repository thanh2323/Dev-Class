using DevClass.Application.Features.Rooms.Commands.CreateRoom;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DevClass.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<CreateRoomResult> Create([FromBody] CreateRoomCommand command)
    {
        return await _mediator.Send(command);
    }
}