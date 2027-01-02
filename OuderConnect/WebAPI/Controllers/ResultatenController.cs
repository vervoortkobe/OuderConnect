using Application.CQRS.Resultaten;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class ResultatenController(IMediator mediator) : ApiControllerBase
{
    /// <summary>Returns all results.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await mediator.Send(new GetAllQuery()));
    }

    /// <summary>Returns all results of one child, one per subject.</summary>
    [HttpGet("kind/{kindId:int}")]
    public async Task<IActionResult> GetByKindId(int kindId)
    {
        return Ok(await mediator.Send(new GetByKindQuery { KindId = kindId }));
    }
}
