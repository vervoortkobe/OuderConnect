using Application.CQRS.Ouders;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class OudersController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all parents.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await mediator.Send(new GetAllQuery()));
    }

    /// <summary>Returns one parent.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ouder = await mediator.Send(new GetByIdQuery { Id = id });
        return ouder == null ? NotFound() : Ok(ouder);
    }

    /// <summary>Returns a parent by e-mail address.</summary>
    [HttpGet("by-email")]
    public async Task<IActionResult> GetByEmail([FromQuery] string email)
    {
        var ouder = await mediator.Send(new GetByEmailQuery { Email = email });
        return ouder == null ? NotFound() : Ok(ouder);
    }

    /// <summary>Creates a new parent.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OuderDTO ouder)
    {
        var created = await mediator.Send(new AddCommand { Ouder = ouder });
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates a parent.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] OuderDTO ouder)
    {
        return Ok(await mediator.Send(new UpdateCommand { Id = id, Ouder = ouder }));
    }

    /// <summary>Deletes a parent.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await mediator.Send(new DeleteCommand { Id = id });
        return NoContent();
    }
}
