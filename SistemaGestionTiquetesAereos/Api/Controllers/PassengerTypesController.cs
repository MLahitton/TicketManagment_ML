using AirlineTicketSystem.Api.Dtos.PassengerTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PassengerTypesController : ControllerBase
{
    private readonly ISender _sender;

    public PassengerTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PassengerTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PassengerTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPassengerTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PassengerTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PassengerTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PassengerTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPassengerTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PassengerTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePassengerTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePassengerTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePassengerTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePassengerTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePassengerTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
