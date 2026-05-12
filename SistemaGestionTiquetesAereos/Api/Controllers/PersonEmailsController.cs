using AirlineTicketSystem.Api.Dtos.PersonEmails;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PersonEmailsController : ControllerBase
{
    private readonly ISender _sender;

    public PersonEmailsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonEmailDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonEmailDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPersonEmailsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PersonEmailDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PersonEmailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonEmailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPersonEmailByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PersonEmailDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePersonEmailRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePersonEmailCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePersonEmailRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePersonEmailCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePersonEmailCommand(id), cancellationToken);
        return NoContent();
    }
}
