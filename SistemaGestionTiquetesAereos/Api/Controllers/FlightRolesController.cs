using AirlineTicketSystem.Api.Dtos.FlightRoles;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FlightRolesController : ControllerBase
{
    private readonly ISender _sender;

    public FlightRolesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightRoleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightRoleDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightRolesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FlightRoleDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlightRoleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlightRoleDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFlightRoleByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FlightRoleDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFlightRoleRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFlightRoleCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightRoleRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFlightRoleCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFlightRoleCommand(id), cancellationToken);
        return NoContent();
    }
}
