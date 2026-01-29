using Microsoft.AspNetCore.Mvc;
using LaboProject.Models;
using LaboProject.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LaboProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipeController : ControllerBase
    {
        private readonly IEquipeRepository _repository;

        public EquipeController(IEquipeRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Equipe
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipe>>> GetAll()
        {
            var equipes = await _repository.FindAllAsync();
            return Ok(equipes);
        }

        // GET: api/Equipe/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Equipe>> GetById(long id)
        {
            var equipe = await _repository.FindByIdAsync(id);
            if (equipe == null)
                return NotFound();
            return Ok(equipe);
        }

        // POST: api/Equipe
        [HttpPost]
        public async Task<ActionResult<Equipe>> Create(Equipe equipe)
        {
            var createdEquipe = await _repository.AddAsync(equipe);
            return CreatedAtAction(nameof(GetById), new { id = createdEquipe.Id }, createdEquipe);
        }

        // PUT: api/Equipe/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, Equipe equipe)
        {
            if (id != equipe.Id)
                return BadRequest();

            await _repository.UpdateAsync(equipe);
            return NoContent();
        }

        // DELETE: api/Equipe/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _repository.RemoveAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
