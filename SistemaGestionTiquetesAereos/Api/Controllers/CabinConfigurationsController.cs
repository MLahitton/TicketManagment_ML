using AirlineTicketSystem.Api.Dtos.CabinConfigurations;
using AirlineTicketSystem.Application.UseCases;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CabinConfigurationsController : ControllerBase
{
    private readonly ISender _sender;

    public CabinConfigurationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CabinConfigurationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CabinConfigurationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCabinConfigurationsQuery(), cancellationToken);
        return Ok(result.Adapt<IReadOnlyList<CabinConfigurationDto>>());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CabinConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CabinConfigurationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCabinConfigurationByIdQuery(id), cancellationToken);
        return Ok(result.Adapt<CabinConfigurationDto>());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCabinConfigurationRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateCabinConfigurationCommand>();
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCabinConfigurationRequest request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateCabinConfigurationCommand>() with { Id = id };
        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCabinConfigurationCommand(id), cancellationToken);
        return NoContent();
    }
}
