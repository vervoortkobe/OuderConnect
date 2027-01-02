using Application.CQRS.Vakken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class VakkenController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all subjects.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await mediator.Send(new GetAllQuery()));
    }

    /// <summary>Returns one subject.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vak = await mediator.Send(new GetByIdQuery { Id = id });
        return vak == null ? NotFound() : Ok(vak);
    }

    /// <summary>Returns a subject by exact name.</summary>
    [HttpGet("by-naam")]
    public async Task<IActionResult> GetByNaam([FromQuery] string naam)
    {
        var vak = await mediator.Send(new GetByNaamQuery { Naam = naam });
        return vak == null ? NotFound() : Ok(vak);
    }
}
