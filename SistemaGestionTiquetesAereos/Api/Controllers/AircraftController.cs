using AirlineTicketSystem.Api.Dtos.Aircraft;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AircraftController : ControllerBase
{
    private readonly ISender _sender;

    public AircraftController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AircraftDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AircraftDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AircraftDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AircraftDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AircraftDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AircraftDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAircraftRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAircraftCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAircraftRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAircraftCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAircraftCommand(id), cancellationToken);
        return NoContent();
    }
}
