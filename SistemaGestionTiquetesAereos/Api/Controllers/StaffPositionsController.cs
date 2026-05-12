using AirlineTicketSystem.Api.Dtos.StaffPositions;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StaffPositionsController : ControllerBase
{
    private readonly ISender _sender;

    public StaffPositionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StaffPositionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StaffPositionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStaffPositionsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<StaffPositionDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(StaffPositionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffPositionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStaffPositionByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<StaffPositionDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateStaffPositionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateStaffPositionCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffPositionRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateStaffPositionCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteStaffPositionCommand(id), cancellationToken);
        return NoContent();
    }
}
