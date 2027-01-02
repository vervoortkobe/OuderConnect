using Microsoft.AspNetCore.Mvc;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Interfaces;

namespace OuderConnect.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AfsprakenController : ControllerBase
    {
        private readonly IAfspraakService _afspraakService;

        public AfsprakenController(IAfspraakService afspraakService)
        {
            _afspraakService = afspraakService;
        }

        /// <summary>Returns all appointments.</summary>
        [HttpGet]
        public async Task<ActionResult<List<AfspraakDTO>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _afspraakService.GetAllAsync(cancellationToken));
        }

        /// <summary>Returns one appointment.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AfspraakDTO>> GetById(int id, CancellationToken cancellationToken)
        {
            var afspraak = await _afspraakService.GetByIdAsync(id, cancellationToken);
            return afspraak == null ? NotFound() : Ok(afspraak);
        }

        /// <summary>Returns appointments for a child.</summary>
        [HttpGet("kind/{kindId:int}")]
        public async Task<ActionResult<List<AfspraakDTO>>> GetByKindId(int kindId, CancellationToken cancellationToken)
        {
            return Ok(await _afspraakService.GetByKindIdAsync(kindId, cancellationToken));
        }

        /// <summary>Returns appointments for all children of one parent.</summary>
        [HttpGet("ouder/{ouderId:int}")]
        public async Task<ActionResult<List<AfspraakDTO>>> GetByOuderId(int ouderId, CancellationToken cancellationToken)
        {
            return Ok(await _afspraakService.GetByOuderIdAsync(ouderId, cancellationToken));
        }

        /// <summary>Creates a new appointment.</summary>
        [HttpPost]
        public async Task<ActionResult<AfspraakDTO>> Create(
            [FromBody] CreateAfspraakRequest request,
            CancellationToken cancellationToken)
        {
            var afspraak = await _afspraakService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = afspraak.Id }, afspraak);
        }

        /// <summary>Updates an appointment.</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AfspraakDTO>> Update(
            int id,
            [FromBody] UpdateAfspraakRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _afspraakService.UpdateAsync(id, request, cancellationToken));
        }

        /// <summary>Deletes an appointment.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _afspraakService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
