using AirlineTicketSystem.Api.Dtos.TicketStatuses;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TicketStatusesController : ControllerBase
{
    private readonly ISender _sender;

    public TicketStatusesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TicketStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TicketStatusDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTicketStatusesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<TicketStatusDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TicketStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketStatusDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTicketStatusByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<TicketStatusDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTicketStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateTicketStatusCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTicketStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateTicketStatusCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTicketStatusCommand(id), cancellationToken);
        return NoContent();
    }
}
