using AirlineTicketSystem.Api.Dtos.FlightAssignments;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightAssignmentsController : ControllerBase
{
    private readonly ISender _sender;

    public FlightAssignmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightAssignmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightAssignmentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightAssignmentsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FlightAssignmentDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlightAssignmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlightAssignmentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightAssignmentByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FlightAssignmentDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFlightAssignmentRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFlightAssignmentCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightAssignmentRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFlightAssignmentCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFlightAssignmentCommand(id), cancellationToken);
        return NoContent();
    }
}
