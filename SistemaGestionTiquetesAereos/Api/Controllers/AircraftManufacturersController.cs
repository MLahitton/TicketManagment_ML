using AirlineTicketSystem.Api.Dtos.AircraftManufacturers;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AircraftManufacturersController : ControllerBase
{
    private readonly ISender _sender;

    public AircraftManufacturersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AircraftManufacturerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AircraftManufacturerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftManufacturersQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AircraftManufacturerDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AircraftManufacturerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AircraftManufacturerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftManufacturerByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AircraftManufacturerDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAircraftManufacturerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAircraftManufacturerCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAircraftManufacturerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAircraftManufacturerCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAircraftManufacturerCommand(id), cancellationToken);
        return NoContent();
    }
}
