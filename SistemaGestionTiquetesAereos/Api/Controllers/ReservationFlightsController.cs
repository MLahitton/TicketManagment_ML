using AirlineTicketSystem.Api.Dtos.ReservationFlights;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReservationFlightsController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationFlightsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationFlightDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationFlightDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationFlightsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<ReservationFlightDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReservationFlightDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationFlightDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationFlightByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<ReservationFlightDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReservationFlightRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateReservationFlightCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationFlightRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateReservationFlightCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteReservationFlightCommand(id), cancellationToken);
        return NoContent();
    }
}
