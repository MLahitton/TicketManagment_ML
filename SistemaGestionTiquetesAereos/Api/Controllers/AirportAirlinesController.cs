using AirlineTicketSystem.Api.Dtos.AirportAirlines;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AirportAirlinesController : ControllerBase
{
    private readonly ISender _sender;

    public AirportAirlinesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AirportAirlineDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AirportAirlineDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAirportAirlinesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AirportAirlineDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AirportAirlineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirportAirlineDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAirportAirlineByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AirportAirlineDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAirportAirlineRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAirportAirlineCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAirportAirlineRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAirportAirlineCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAirportAirlineCommand(id), cancellationToken);
        return NoContent();
    }
}
