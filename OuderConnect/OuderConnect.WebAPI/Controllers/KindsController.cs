using Microsoft.AspNetCore.Mvc;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Interfaces;

namespace OuderConnect.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class KindsController : ControllerBase
    {
        private readonly IKindService _kindService;

        public KindsController(IKindService kindService)
        {
            _kindService = kindService;
        }

        /// <summary>Returns all children.</summary>
        [HttpGet]
        public async Task<ActionResult<List<KindDTO>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _kindService.GetAllAsync(cancellationToken));
        }

        /// <summary>Returns one child.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<KindDTO>> GetById(int id, CancellationToken cancellationToken)
        {
            var kind = await _kindService.GetByIdAsync(id, cancellationToken);
            return kind == null ? NotFound() : Ok(kind);
        }

        /// <summary>Returns all children of one parent.</summary>
        [HttpGet("ouder/{ouderId:int}")]
        public async Task<ActionResult<List<KindDTO>>> GetByOuderId(int ouderId, CancellationToken cancellationToken)
        {
            return Ok(await _kindService.GetByOuderIdAsync(ouderId, cancellationToken));
        }

        /// <summary>Creates a new child.</summary>
        [HttpPost]
        public async Task<ActionResult<KindDTO>> Create(
            [FromBody] CreateKindRequest request,
            CancellationToken cancellationToken)
        {
            var kind = await _kindService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = kind.Id }, kind);
        }

        /// <summary>Updates a child.</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<KindDTO>> Update(
            int id,
            [FromBody] CreateKindRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _kindService.UpdateAsync(id, request, cancellationToken));
        }

        /// <summary>Deletes a child.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _kindService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
