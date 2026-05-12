using AirlineTicketSystem.Api.Dtos.PersonPhones;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PersonPhonesController : ControllerBase
{
    private readonly ISender _sender;

    public PersonPhonesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonPhoneDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonPhoneDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPersonPhonesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<PersonPhoneDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PersonPhoneDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonPhoneDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPersonPhoneByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<PersonPhoneDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePersonPhoneRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreatePersonPhoneCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePersonPhoneRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdatePersonPhoneCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeletePersonPhoneCommand(id), cancellationToken);
        return NoContent();
    }
}
