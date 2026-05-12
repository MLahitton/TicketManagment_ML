using AirlineTicketSystem.Api.Dtos.PhoneCodes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PhoneCodesController : ControllerBase
{
    private readonly ISender _sender;

    public PhoneCodesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PhoneCodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PhoneCodeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPhoneCodesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PhoneCodeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PhoneCodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PhoneCodeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPhoneCodeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PhoneCodeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePhoneCodeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePhoneCodeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePhoneCodeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePhoneCodeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePhoneCodeCommand(id), cancellationToken);
        return NoContent();
    }
}
