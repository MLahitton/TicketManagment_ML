using AirlineTicketSystem.Api.Dtos.CardTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CardTypesController : ControllerBase
{
    private readonly ISender _sender;

    public CardTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CardTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CardTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCardTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<CardTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CardTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CardTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCardTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<CardTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCardTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateCardTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCardTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateCardTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCardTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
