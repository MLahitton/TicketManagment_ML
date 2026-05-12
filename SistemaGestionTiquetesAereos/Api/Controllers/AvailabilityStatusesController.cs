using AirlineTicketSystem.Api.Dtos.AvailabilityStatuses;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AvailabilityStatusesController : ControllerBase
{
    private readonly ISender _sender;

    public AvailabilityStatusesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AvailabilityStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AvailabilityStatusDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAvailabilityStatusesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AvailabilityStatusDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AvailabilityStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AvailabilityStatusDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAvailabilityStatusByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AvailabilityStatusDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAvailabilityStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAvailabilityStatusCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAvailabilityStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAvailabilityStatusCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAvailabilityStatusCommand(id), cancellationToken);
        return NoContent();
    }
}
