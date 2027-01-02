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

    /// <summary>Returns all appointments for one teacher.</summary>
    [HttpGet("leerkracht/{leerkrachtId:int}")]
    public async Task<IActionResult> GetByLeerkrachtId(int leerkrachtId)
    {
        return Ok(await mediator.Send(new GetByLeerkrachtIdQuery { LeerkrachtId = leerkrachtId }));
    }

    /// <summary>
    /// Returns all appointment slots of one teacher on one date (17:40-21:20, blocks of 20 minutes, break 19:20-19:40).
    /// The overview includes the break with status "Pauze" and never exposes parent or child names.
    /// Every slot has status "Vrij", "Bezet" or "Pauze"; only free slots have beschikbaar = true.
    /// </summary>
    [HttpGet("leerkracht/{leerkrachtId:int}/timeslots")]
    public async Task<IActionResult> GetTimeslots(int leerkrachtId, [FromQuery] DateOnly? datum)
    {
        if (!datum.HasValue)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad request",
                Detail = "Geef datum mee in het formaat yyyy-MM-dd."
            });
        }

        var overzicht = await mediator.Send(new GetTimeslotsQuery
        {
            LeerkrachtId = leerkrachtId,
            Datum = datum.Value
        });

        return overzicht == null ? NotFound() : Ok(overzicht);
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
