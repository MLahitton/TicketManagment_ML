using AirlineTicketSystem.Api.Dtos.Passengers;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PassengersController : ControllerBase
{
    private readonly ISender _sender;

    public PassengersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PassengerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PassengerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPassengersQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PassengerDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PassengerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PassengerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPassengerByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PassengerDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePassengerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePassengerCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePassengerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePassengerCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePassengerCommand(id), cancellationToken);
        return NoContent();
    }
}
