using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjektniMenadzmentAPI.Models.Domain;
using ProjektniMenadzmentAPI.Models.ViewModels;
using ProjektniMenadzmentAPI.Repositories.Interfaces;

namespace ProjektniMenadzmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZanroviController : ControllerBase
    {
        private readonly IZanroviRepository _zanroviRepository;
        public ZanroviController(IZanroviRepository zanroviRepository)
        {
            _zanroviRepository = zanroviRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ReturnAllZanrovi()
        {
            var zanrovi = await _zanroviRepository.GetAllAsync();
            return Ok(zanrovi);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ReturnZanrById(Guid id)
        {
            var zanr = await _zanroviRepository.GetByIdAsync(id);
            if (zanr == null)
            {
                return NotFound();
            }
            return Ok(zanr);
        }

        [HttpPost]
        public async Task<IActionResult> CreateZanr([FromForm] CreateZanrRequest createZanr)
        {
            var zanr = new Zanrovi
            {
                Id = Guid.NewGuid(),
                Naziv = createZanr.Naziv
            };

            await _zanroviRepository.CreateAsync(zanr);

            return CreatedAtAction(nameof(ReturnZanrById), new { id = zanr.Id }, zanr);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateZanr(Guid id, [FromForm] CreateZanrRequest updateZanr)
        {
            var existingZanr = await _zanroviRepository.GetByIdAsync(id);
            if (existingZanr == null)
            {
                return NotFound();
            }
            existingZanr.Naziv = updateZanr.Naziv;
            var updatedZanr = await _zanroviRepository.UpdateAsync(existingZanr);
            return Ok(updatedZanr);
        }
    }
}
