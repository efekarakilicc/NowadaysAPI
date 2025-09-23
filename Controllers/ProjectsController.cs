using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;

namespace Nowadays.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly NowadaysDbContext _db;
        public ProjectsController(NowadaysDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Projects.Include(p => p.Company).ToListAsync(ct);
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetProjectById")]
        public async Task<ActionResult<Project>> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _db.Projects.Include(p => p.Company).FirstOrDefaultAsync(p => p.Id == id, ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        public record CreateProjectRequest(string Name, int CompanyId);

        [HttpPost]
        public async Task<ActionResult<Project>> CreateAsync([FromBody] CreateProjectRequest req, CancellationToken ct)
        {
            var companyExists = await _db.Companies.AnyAsync(c => c.Id == req.CompanyId, ct);
            if (!companyExists) return BadRequest("Company not found.");

            var entity = new Project { Name = req.Name, CompanyId = req.CompanyId };
            _db.Projects.Add(entity);
            await _db.SaveChangesAsync(ct);
            return CreatedAtRoute("GetProjectById", new { id = entity.Id }, entity);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Project updated, CancellationToken ct)
        {
            if (id != updated.Id) return BadRequest("Id mismatch.");
            var exists = await _db.Projects.AnyAsync(p => p.Id == id, ct);
            if (!exists) return NotFound();
            _db.Entry(updated).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Projects.FindAsync([id], ct);
            if (entity == null) return NotFound();
            _db.Projects.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}




