using AirlineTicketSystem.Api.Dtos.AircraftModels;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AircraftModelsController : ControllerBase
{
    private readonly ISender _sender;

    public AircraftModelsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AircraftModelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AircraftModelDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftModelsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AircraftModelDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AircraftModelDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AircraftModelDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAircraftModelByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AircraftModelDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAircraftModelRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAircraftModelCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAircraftModelRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAircraftModelCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAircraftModelCommand(id), cancellationToken);
        return NoContent();
    }
}
