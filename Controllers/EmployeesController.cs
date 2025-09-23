using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;
using Nowadays.API.Services;

namespace Nowadays.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly NowadaysDbContext _db;
        private readonly ITCKimlikService _tcService;

        public EmployeesController(NowadaysDbContext db, ITCKimlikService tcService)
        {
            _db = db;
            _tcService = tcService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Employees.ToListAsync(ct);
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetEmployeeById")]
        public async Task<ActionResult<Employee>> GetByIdAsync(int id, CancellationToken ct)
        {
            var item = await _db.Employees.FindAsync([id], ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        public record CreateEmployeeRequest(string Name, string TCKimlikNo, string FirstName, string LastName, int BirthYear);

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateAsync([FromBody] CreateEmployeeRequest req, CancellationToken ct)
        {
            if (!await _tcService.ValidateAsync(req.TCKimlikNo, req.FirstName, req.LastName, req.BirthYear, ct))
            {
                return BadRequest("TC Kimlik No geçersiz.");
            }

            var entity = new Employee
            {
                Name = req.Name,
                TCKimlikNo = req.TCKimlikNo
            };
            _db.Employees.Add(entity);
            await _db.SaveChangesAsync(ct);
            return CreatedAtRoute("GetEmployeeById", new { id = entity.Id }, entity);
        }

        public record UpdateEmployeeRequest(int Id, string Name, string TCKimlikNo, string FirstName, string LastName, int BirthYear);

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateEmployeeRequest updated, CancellationToken ct)
        {
            if (id != updated.Id) return BadRequest("Id uyumsuz.");
            if (!string.IsNullOrWhiteSpace(updated.TCKimlikNo))
            {
                if (!await _tcService.ValidateAsync(updated.TCKimlikNo, updated.FirstName, updated.LastName, updated.BirthYear, ct))
                {
                    return BadRequest("TC Kimlik No geçersiz.");
                }
            }

            var entity = await _db.Employees.FindAsync([id], ct);
            if (entity == null) return NotFound();

            entity.Name = updated.Name;
            entity.TCKimlikNo = updated.TCKimlikNo;
            _db.Entry(entity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Employees.FindAsync([id], ct);
            if (entity == null) return NotFound();
            _db.Employees.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}


