using AirlineTicketSystem.Api.Dtos.CardIssuers;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CardIssuersController : ControllerBase
{
    private readonly ISender _sender;

    public CardIssuersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CardIssuerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CardIssuerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCardIssuersQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<CardIssuerDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CardIssuerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CardIssuerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCardIssuerByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<CardIssuerDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCardIssuerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateCardIssuerCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCardIssuerRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateCardIssuerCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCardIssuerCommand(id), cancellationToken);
        return NoContent();
    }
}
