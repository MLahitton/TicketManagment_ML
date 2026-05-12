using AirlineTicketSystem.Api.Dtos.InvoiceItems;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InvoiceItemsController : ControllerBase
{
    private readonly ISender _sender;

    public InvoiceItemsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<InvoiceItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<InvoiceItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetInvoiceItemsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<InvoiceItemDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(InvoiceItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceItemDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetInvoiceItemByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<InvoiceItemDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceItemRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateInvoiceItemCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInvoiceItemRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateInvoiceItemCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteInvoiceItemCommand(id), cancellationToken);
        return NoContent();
    }
}
