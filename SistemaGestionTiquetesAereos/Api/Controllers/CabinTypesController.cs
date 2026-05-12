using AirlineTicketSystem.Api.Dtos.CabinTypes;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CabinTypesController : ControllerBase
{
    private readonly ISender _sender;

    public CabinTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CabinTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CabinTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCabinTypesQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<CabinTypeDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CabinTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CabinTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCabinTypeByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<CabinTypeDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCabinTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateCabinTypeCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCabinTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateCabinTypeCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCabinTypeCommand(id), cancellationToken);
        return NoContent();
    }
}
