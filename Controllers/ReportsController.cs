using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;

namespace Nowadays.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly NowadaysDbContext _db;

        public ReportsController(NowadaysDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Report>>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Reports.ToListAsync(ct);
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetReportById")]
        public async Task<ActionResult<Report>> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _db.Reports.FindAsync([id], ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        public record CreateReportRequest(string Title, string Description, string ReportType, string Content);

        [HttpPost]
        public async Task<ActionResult<Report>> CreateAsync([FromBody] CreateReportRequest req, CancellationToken ct)
        {
            var entity = new Report
            {
                Title = req.Title,
                Description = req.Description,
                ReportType = req.ReportType,
                Content = req.Content,
                CreatedDate = DateTime.UtcNow
            };
            _db.Reports.Add(entity);
            await _db.SaveChangesAsync(ct);
            return CreatedAtRoute("GetReportById", new { id = entity.Id }, entity);
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Report updated, CancellationToken ct)
        {
            if (id != updated.Id) return BadRequest("Id mismatch.");
            var exists = await _db.Reports.AnyAsync(r => r.Id == id, ct);
            if (!exists) return NotFound();
            _db.Entry(updated).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Reports.FindAsync([id], ct);
            if (entity == null) return NotFound();
            _db.Reports.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // Özel rapor endpoint'leri
        [HttpGet("project/{projectId:int}")]
        public async Task<ActionResult<object>> GetProjectReportAsync(int projectId, CancellationToken ct)
        {
            var project = await _db.Projects
                .Include(p => p.Employees)
                .Include(p => p.Issues)
                .FirstOrDefaultAsync(p => p.Id == projectId, ct);
            
            if (project == null) return NotFound();

            var report = new
            {
                ProjectId = project.Id,
                ProjectName = project.Name,
                EmployeeCount = project.Employees.Count,
                IssueCount = project.Issues.Count,
                AssignedIssues = project.Issues.Select(i => new { i.Id, i.Title, i.Description }).ToList()
            };

            return Ok(report);
        }

        [HttpGet("company/{companyId:int}")]
        public async Task<ActionResult<object>> GetCompanyReportAsync(int companyId, CancellationToken ct)
        {
            var company = await _db.Companies
                .Include(c => c.Projects)
                .ThenInclude(p => p.Employees)
                .Include(c => c.Projects)
                .ThenInclude(p => p.Issues)
                .FirstOrDefaultAsync(c => c.Id == companyId, ct);
            
            if (company == null) return NotFound();

            var report = new
            {
                CompanyId = company.Id,
                CompanyName = company.Name,
                ProjectCount = company.Projects.Count,
                TotalEmployees = company.Projects.SelectMany(p => p.Employees).Distinct().Count(),
                TotalIssues = company.Projects.SelectMany(p => p.Issues).Count()
            };

            return Ok(report);
        }
    }
}