using AirlineTicketSystem.Api.Dtos.RoadTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RoadTypesController : ControllerBase
{
    private readonly ISender _sender;

    public RoadTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RoadTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RoadTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetRoadTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<RoadTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RoadTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoadTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetRoadTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<RoadTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRoadTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateRoadTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoadTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateRoadTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteRoadTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
