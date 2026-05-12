using AirlineTicketSystem.Api.Dtos.FlightStatuses;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightStatusesController : ControllerBase
{
    private readonly ISender _sender;

    public FlightStatusesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightStatusDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightStatusesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FlightStatusDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlightStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlightStatusDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightStatusByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FlightStatusDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFlightStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFlightStatusCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFlightStatusCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFlightStatusCommand(id), cancellationToken);
        return NoContent();
    }
}
