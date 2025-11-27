using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjektniMenadzmentAPI.Models.Domain;
using ProjektniMenadzmentAPI.Models.ViewModels;
using ProjektniMenadzmentAPI.Repositories.Interfaces;

namespace ProjektniMenadzmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResursiController : ControllerBase
    {
        private readonly IResursiRepository _resursiRepository;
        public ResursiController(IResursiRepository resursiRepository)
        {
            _resursiRepository = resursiRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllResursi()
        {
            var resursi = await _resursiRepository.GetAllAsync();
            return Ok(resursi);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetResursById(Guid id)
        {
            var resurs = await _resursiRepository.GetByIdAsync(id);
            if (resurs != null)
            {
                return Ok(resurs);              
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CreateResurs([FromForm] CreateResursRequest createResurs)
        {
            var resurs = new Resursi
            {
                Id = Guid.NewGuid(),
                Naziv = createResurs.Naziv,
                Tip = createResurs.Tip,
                Opis = createResurs.Opis,
                Cena = createResurs.Cena,
            };
            await _resursiRepository.CreateAsync(resurs);
            return CreatedAtAction(nameof(GetResursById), new { id = resurs.Id }, resurs);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResurs(Guid id, [FromForm] CreateResursRequest updateResurs)
        {
            var existingResurs = await _resursiRepository.GetByIdAsync(id);

            if (existingResurs != null)
            {
                existingResurs.Naziv = updateResurs.Naziv;
                existingResurs.Tip = updateResurs.Tip;
                existingResurs.Opis = updateResurs.Opis;
                existingResurs.Cena = updateResurs.Cena;
                var updatedResurs = await _resursiRepository.UpdateAsync(existingResurs);
                return Ok(updatedResurs);
            }

            return NotFound();
        }
    }
}
