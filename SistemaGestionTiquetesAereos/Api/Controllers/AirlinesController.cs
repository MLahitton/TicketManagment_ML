using AirlineTicketSystem.Api.Dtos.Airlines;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AirlinesController : ControllerBase
{
    private readonly ISender _sender;

    public AirlinesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AirlineDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AirlineDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAirlinesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<AirlineDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AirlineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirlineDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAirlineByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<AirlineDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAirlineRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateAirlineCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAirlineRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateAirlineCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteAirlineCommand(id), cancellationToken);
        return NoContent();
    }
}
