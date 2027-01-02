using Application.CQRS.Leerkrachten;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class LeerkrachtenController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all teachers, optionally filtered by name, subject (name or id) or class.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? naam,
        [FromQuery] string? vak,
        [FromQuery] int? vakId,
        [FromQuery] string? klas)
    {
        return Ok(await mediator.Send(new GetAllQuery { Naam = naam, Vak = vak, VakId = vakId, Klas = klas }));
    }

    /// <summary>Returns one teacher.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var leerkracht = await mediator.Send(new GetByIdQuery { Id = id });
        return leerkracht == null ? NotFound() : Ok(leerkracht);
    }

    /// <summary>Returns a teacher by e-mail address.</summary>
    [HttpGet("by-email")]
    public async Task<IActionResult> GetByEmail([FromQuery] string email)
    {
        var leerkracht = await mediator.Send(new GetByEmailQuery { Email = email });
        return leerkracht == null ? NotFound() : Ok(leerkracht);
    }

    /// <summary>Returns a teacher by exact full name.</summary>
    [HttpGet("by-naam")]
    public async Task<IActionResult> GetByNaam([FromQuery] string naam)
    {
        var leerkracht = await mediator.Send(new GetByNaamQuery { Naam = naam });
        return leerkracht == null ? NotFound() : Ok(leerkracht);
    }
}
