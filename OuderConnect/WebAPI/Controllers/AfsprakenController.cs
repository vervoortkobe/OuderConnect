using Application.CQRS.Afspraken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class AfsprakenController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all appointments.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await mediator.Send(new GetAllQuery()));
    }

    /// <summary>Returns one appointment.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var afspraak = await mediator.Send(new GetByIdQuery { Id = id });
        return afspraak == null ? NotFound() : Ok(afspraak);
    }

    /// <summary>Returns appointments for a child.</summary>
    [HttpGet("kind/{kindId:int}")]
    public async Task<IActionResult> GetByKindId(int kindId)
    {
        return Ok(await mediator.Send(new GetByKindIdQuery { KindId = kindId }));
    }

    /// <summary>Returns appointments for all children of one parent.</summary>
    [HttpGet("ouder/{ouderId:int}")]
    public async Task<IActionResult> GetByOuderId(int ouderId)
    {
        return Ok(await mediator.Send(new GetByOuderIdQuery { OuderId = ouderId }));
    }

    /// <summary>Returns all parent-teacher appointments for one teacher.</summary>
    [HttpGet("leerkracht/{leerkrachtId:int}")]
    public async Task<IActionResult> GetByLeerkrachtId(int leerkrachtId)
    {
        return Ok(await mediator.Send(new GetByLeerkrachtIdQuery { LeerkrachtId = leerkrachtId }));
    }

    /// <summary>Creates a new appointment.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AfspraakDTO afspraak)
    {
        var created = await mediator.Send(new AddCommand { Afspraak = afspraak });
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates an appointment.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAfspraakDTO afspraak)
    {
        return Ok(await mediator.Send(new UpdateCommand { Id = id, Afspraak = afspraak }));
    }

    /// <summary>Deletes an appointment.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await mediator.Send(new DeleteCommand { Id = id });
        return NoContent();
    }
}
