using Microsoft.AspNetCore.Mvc;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Interfaces;

namespace OuderConnect.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OudersController : ControllerBase
    {
        private readonly IOuderService _ouderService;

        public OudersController(IOuderService ouderService)
        {
            _ouderService = ouderService;
        }

        /// <summary>Returns all parents.</summary>
        [HttpGet]
        public async Task<ActionResult<List<OuderDTO>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _ouderService.GetAllAsync(cancellationToken));
        }

        /// <summary>Returns one parent.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OuderDTO>> GetById(int id, CancellationToken cancellationToken)
        {
            var ouder = await _ouderService.GetByIdAsync(id, cancellationToken);
            return ouder == null ? NotFound() : Ok(ouder);
        }

        /// <summary>Returns a parent by e-mail address.</summary>
        [HttpGet("by-email")]
        public async Task<ActionResult<OuderDTO>> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
        {
            var ouder = await _ouderService.GetByEmailAsync(email, cancellationToken);
            return ouder == null ? NotFound() : Ok(ouder);
        }

        /// <summary>Creates a new parent.</summary>
        [HttpPost]
        public async Task<ActionResult<OuderDTO>> Create(
            [FromBody] CreateOuderRequest request,
            CancellationToken cancellationToken)
        {
            var ouder = await _ouderService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = ouder.Id }, ouder);
        }

        /// <summary>Updates a parent.</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<OuderDTO>> Update(
            int id,
            [FromBody] CreateOuderRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _ouderService.UpdateAsync(id, request, cancellationToken));
        }

        /// <summary>Deletes a parent.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _ouderService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
