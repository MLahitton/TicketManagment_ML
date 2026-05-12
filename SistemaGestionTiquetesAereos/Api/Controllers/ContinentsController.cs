using AirlineTicketSystem.Api.Dtos.Continents;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContinentsController : ControllerBase
{
    private readonly ISender _sender;

    public ContinentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ContinentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ContinentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetContinentsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<ContinentDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContinentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContinentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetContinentByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<ContinentDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateContinentRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateContinentCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContinentRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateContinentCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteContinentCommand(id), cancellationToken);
        return NoContent();
    }
}
