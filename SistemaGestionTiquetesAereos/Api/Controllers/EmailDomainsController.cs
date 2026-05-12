using AirlineTicketSystem.Api.Dtos.EmailDomains;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmailDomainsController : ControllerBase
{
    private readonly ISender _sender;

    public EmailDomainsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmailDomainDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EmailDomainDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmailDomainsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<EmailDomainDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmailDomainDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmailDomainDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmailDomainByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<EmailDomainDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmailDomainRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateEmailDomainCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmailDomainRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateEmailDomainCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteEmailDomainCommand(id), cancellationToken);
        return NoContent();
    }
}
