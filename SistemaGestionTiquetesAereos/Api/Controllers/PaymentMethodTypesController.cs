using AirlineTicketSystem.Api.Dtos.PaymentMethodTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PaymentMethodTypesController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentMethodTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentMethodTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PaymentMethodTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPaymentMethodTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PaymentMethodTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PaymentMethodTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentMethodTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPaymentMethodTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PaymentMethodTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentMethodTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePaymentMethodTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePaymentMethodTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePaymentMethodTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePaymentMethodTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
