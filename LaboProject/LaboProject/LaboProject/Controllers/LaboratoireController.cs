using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LaboProject.Models;
using LaboProject.UoW;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LaboProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LaboratoireController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public LaboratoireController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/laboratoire
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Laboratoire>>> GetAll()
        {
            // Si tu veux inclure les équipes : _uow.Laboratoires.Query.Include(l => l.Equipes)
            var labs = await _uow.Laboratoires.FindAllAsync();
            return Ok(labs);
        }

        // GET: api/laboratoire/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Laboratoire>> GetById(long id)
        {
            // Avec Include (si nécessaire) :
            // var lab = await _uow.Laboratoires.Query.Include(l => l.Equipes).FirstOrDefaultAsync(l => l.Id == id);

            var lab = await _uow.Laboratoires.FindByIdAsync(id);
            if (lab is null) return NotFound();
            return Ok(lab);
        }

        // POST: api/laboratoire
        [HttpPost]
        public async Task<ActionResult<Laboratoire>> Create([FromBody] Laboratoire dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _uow.Laboratoires.AddAsync(dto);

            // Si tu passes à un UoW “pur”, remplace la ligne ci-dessus par:
            // await _uow.Laboratoires.AddAsync(dto);
            // await _uow.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/laboratoire/5
        [HttpPut("{id:long}")]
        public async Task<ActionResult<Laboratoire>> Update(long id, [FromBody] Laboratoire dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Vérifier existence
            var existing = await _uow.Laboratoires.FindByIdAsync(id);
            if (existing is null) return NotFound();

            // Mettre à jour les champs nécessaires
            existing.Nom = dto.Nom;
            existing.Abrev = dto.Abrev;
            existing.Date = dto.Date;

            var updated = await _uow.Laboratoires.UpdateAsync(existing);

            // Version UoW “pur”:
            // await _uow.Laboratoires.UpdateAsync(existing);
            // await _uow.SaveChangesAsync();

            return Ok(updated);
        }

        // DELETE: api/laboratoire/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var removed = await _uow.Laboratoires.RemoveAsync(id);

            // Version UoW “pur”:
            // var existing = await _uow.Laboratoires.FindByIdAsync(id);
            // if (existing is null) return NotFound();
            // await _uow.Laboratoires.RemoveAsync(id);
            // await _uow.SaveChangesAsync();

            if (!removed) return NotFound();
            return NoContent();
        }

        // GET: api/laboratoire/5/with-equipes
        [HttpGet("{id:long}/with-equipes")]
        public async Task<ActionResult<Laboratoire>> GetWithEquipes(long id)
        {
            var lab = await _uow.Laboratoires.Query
                .Include(l => l.Equipes)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lab is null) return NotFound();
            return Ok(lab);
        }
    }
}
