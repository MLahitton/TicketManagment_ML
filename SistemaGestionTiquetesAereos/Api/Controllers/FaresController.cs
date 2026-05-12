using AirlineTicketSystem.Api.Dtos.Fares;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FaresController : ControllerBase
{
    private readonly ISender _sender;

    public FaresController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FareDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FareDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFaresQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<FareDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FareDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FareDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetFareByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<FareDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFareRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateFareCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFareRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateFareCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFareCommand(id), cancellationToken);
        return NoContent();
    }
}
