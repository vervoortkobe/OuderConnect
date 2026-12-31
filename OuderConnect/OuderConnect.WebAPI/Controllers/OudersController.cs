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
        private readonly IOuderService _ouerService;

        public OudersController(IOuderService ouderService)
        {
            _ouerService = ouderService;
        }

        /// <summary>Returns all parents.</summary>
        [HttpGet]
        public async Task<ActionResult<List<OuderDTO>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _ouerService.GetAllAsync(cancellationToken));
        }

        /// <summary>Returns one parent.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OuderDTO>> GetById(int id, CancellationToken cancellationToken)
        {
            return Ok(await _ouerService.GetByIdAsync(id, cancellationToken));
        }

        /// <summary>Creates a new parent.</summary>
        [HttpPost]
        public async Task<ActionResult<OuderDTO>> Create(
            [FromBody] CreateOuderRequest request,
            CancellationToken cancellationToken)
        {
            var ouder = await _ouerService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = ouder.Id }, ouder);
        }

        /// <summary>Updates a parent.</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<OuderDTO>> Update(
            int id,
            [FromBody] CreateOuderRequest request,
            CancellationToken cancellationToken)
        {
            return Ok(await _ouerService.UpdateAsync(id, request, cancellationToken));
        }

        /// <summary>Deletes a parent.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _ouerService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}