using AirlineTicketSystem.Api.Dtos.CheckInStatuses;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CheckInStatusesController : ControllerBase
{
    private readonly ISender _sender;

    public CheckInStatusesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CheckInStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CheckInStatusDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCheckInStatusesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<CheckInStatusDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CheckInStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CheckInStatusDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCheckInStatusByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<CheckInStatusDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCheckInStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateCheckInStatusCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCheckInStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateCheckInStatusCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCheckInStatusCommand(id), cancellationToken);
        return NoContent();
    }
}
