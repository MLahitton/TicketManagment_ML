using AirlineTicketSystem.Api.Dtos.StaffAvailabilities;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StaffAvailabilitiesController : ControllerBase
{
    private readonly ISender _sender;

    public StaffAvailabilitiesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StaffAvailabilityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StaffAvailabilityDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStaffAvailabilitiesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<StaffAvailabilityDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(StaffAvailabilityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffAvailabilityDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStaffAvailabilityByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<StaffAvailabilityDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateStaffAvailabilityRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateStaffAvailabilityCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffAvailabilityRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateStaffAvailabilityCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteStaffAvailabilityCommand(id), cancellationToken);
        return NoContent();
    }
}
