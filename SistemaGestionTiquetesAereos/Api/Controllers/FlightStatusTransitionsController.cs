using AirlineTicketSystem.Api.Dtos.FlightStatusTransitions;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightStatusTransitionsController : ControllerBase
{
    private readonly ISender _sender;

    public FlightStatusTransitionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightStatusTransitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightStatusTransitionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightStatusTransitionsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FlightStatusTransitionDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlightStatusTransitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlightStatusTransitionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightStatusTransitionByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FlightStatusTransitionDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFlightStatusTransitionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFlightStatusTransitionCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightStatusTransitionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFlightStatusTransitionCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFlightStatusTransitionCommand(id), cancellationToken);
        return NoContent();
    }
}
