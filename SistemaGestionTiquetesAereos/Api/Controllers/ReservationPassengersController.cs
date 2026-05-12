using AirlineTicketSystem.Api.Dtos.ReservationPassengers;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReservationPassengersController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationPassengersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationPassengerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationPassengerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationPassengersQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<ReservationPassengerDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReservationPassengerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationPassengerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationPassengerByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<ReservationPassengerDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReservationPassengerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateReservationPassengerCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationPassengerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateReservationPassengerCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteReservationPassengerCommand(id), cancellationToken);
        return NoContent();
    }
}
