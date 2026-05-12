using AirlineTicketSystem.Api.Dtos.SeatLocationTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SeatLocationTypesController : ControllerBase
{
    private readonly ISender _sender;

    public SeatLocationTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SeatLocationTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SeatLocationTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSeatLocationTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<SeatLocationTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SeatLocationTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SeatLocationTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSeatLocationTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<SeatLocationTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSeatLocationTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateSeatLocationTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSeatLocationTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateSeatLocationTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteSeatLocationTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
