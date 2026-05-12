using AirlineTicketSystem.Api.Dtos.ReservationStatusTransitions;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReservationStatusTransitionsController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationStatusTransitionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationStatusTransitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationStatusTransitionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationStatusTransitionsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<ReservationStatusTransitionDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReservationStatusTransitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationStatusTransitionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReservationStatusTransitionByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<ReservationStatusTransitionDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReservationStatusTransitionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateReservationStatusTransitionCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationStatusTransitionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateReservationStatusTransitionCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteReservationStatusTransitionCommand(id), cancellationToken);
        return NoContent();
    }
}
