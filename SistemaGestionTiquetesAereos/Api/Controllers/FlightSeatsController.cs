using AirlineTicketSystem.Api.Dtos.FlightSeats;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightSeatsController : ControllerBase
{
    private readonly ISender _sender;

    public FlightSeatsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightSeatDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightSeatDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightSeatsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FlightSeatDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlightSeatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlightSeatDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightSeatByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FlightSeatDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFlightSeatRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFlightSeatCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightSeatRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFlightSeatCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFlightSeatCommand(id), cancellationToken);
        return NoContent();
    }
}
