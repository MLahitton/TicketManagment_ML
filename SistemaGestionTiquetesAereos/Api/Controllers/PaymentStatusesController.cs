using AirlineTicketSystem.Api.Dtos.PaymentStatuses;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PaymentStatusesController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentStatusesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PaymentStatusDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPaymentStatusesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PaymentStatusDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PaymentStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentStatusDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPaymentStatusByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PaymentStatusDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePaymentStatusCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePaymentStatusRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePaymentStatusCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePaymentStatusCommand(id), cancellationToken);
        return NoContent();
    }
}
