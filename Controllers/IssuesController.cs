using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;

namespace Nowadays.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IssuesController : ControllerBase
    {
        private readonly NowadaysDbContext _db;
        public IssuesController(NowadaysDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Issue>>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Issues.Include(i => i.Project).ToListAsync(ct);
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetIssueById")]
        public async Task<ActionResult<Issue>> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _db.Issues.Include(i => i.Project).FirstOrDefaultAsync(i => i.Id == id, ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        public record CreateIssueRequest(string Title, string Description, int ProjectId);

        [HttpPost]
        public async Task<ActionResult<Issue>> CreateAsync([FromBody] CreateIssueRequest req, CancellationToken ct)
        {
            var projectExists = await _db.Projects.AnyAsync(p => p.Id == req.ProjectId, ct);
            if (!projectExists) return BadRequest("Project not found.");
            var entity = new Issue { Title = req.Title, Description = req.Description, ProjectId = req.ProjectId };
            _db.Issues.Add(entity);
            await _db.SaveChangesAsync(ct);
            return CreatedAtRoute("GetIssueById", new { id = entity.Id }, entity);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Issue updated, CancellationToken ct)
        {
            if (id != updated.Id) return BadRequest("Id mismatch.");
            var exists = await _db.Issues.AnyAsync(i => i.Id == id, ct);
            if (!exists) return NotFound();
            _db.Entry(updated).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Issues.FindAsync([id], ct);
            if (entity == null) return NotFound();
            _db.Issues.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}




