using AirlineTicketSystem.Api.Dtos.RouteStops;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RouteStopsController : ControllerBase
{
    private readonly ISender _sender;

    public RouteStopsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RouteStopDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RouteStopDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetRouteStopsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<RouteStopDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RouteStopDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RouteStopDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetRouteStopByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<RouteStopDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRouteStopRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateRouteStopCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRouteStopRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateRouteStopCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteRouteStopCommand(id), cancellationToken);
        return NoContent();
    }
}
