using Application.CQRS.Kinderen;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class KinderenController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all children.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await mediator.Send(new GetAllQuery()));
    }

    /// <summary>Returns one child.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kind = await mediator.Send(new GetByIdQuery { Id = id });
        return kind == null ? NotFound() : Ok(kind);
    }

    /// <summary>Returns all children of one parent.</summary>
    [HttpGet("ouder/{ouderId:int}")]
    public async Task<IActionResult> GetByOuderId(int ouderId)
    {
        return Ok(await mediator.Send(new GetByOuderIdQuery { OuderId = ouderId }));
    }

    /// <summary>Creates a new child.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] KindDTO kind)
    {
        var created = await mediator.Send(new AddCommand { Kind = kind });
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates a child.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] KindDTO kind)
    {
        return Ok(await mediator.Send(new UpdateCommand { Id = id, Kind = kind }));
    }

    /// <summary>Deletes a child.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await mediator.Send(new DeleteCommand { Id = id });
        return NoContent();
    }
}
