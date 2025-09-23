using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;

namespace Nowadays.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly NowadaysDbContext _dbContext;

        public CompaniesController(NowadaysDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Company>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var companies = await _dbContext.Companies
                .Include(c => c.Projects)
                .ToListAsync(cancellationToken);
            return Ok(companies);
        }

        [HttpGet("{id:int}", Name = "GetCompanyById")]
        public async Task<ActionResult<Company>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var company = await _dbContext.Companies
                .Include(c => c.Projects)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (company == null)
            {
                return NotFound();
            }

            return Ok(company);
        }

        [HttpPost]
        public async Task<ActionResult<Company>> CreateAsync([FromBody] Company company, CancellationToken cancellationToken)
        {
            _dbContext.Companies.Add(company);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return CreatedAtRoute("GetCompanyById", new { id = company.Id }, company);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Company updated, CancellationToken cancellationToken)
        {
            if (id != updated.Id)
            {
                return BadRequest("Path id and body id do not match.");
            }

            var exists = await _dbContext.Companies.AnyAsync(c => c.Id == id, cancellationToken);
            if (!exists)
            {
                return NotFound();
            }

            _dbContext.Entry(updated).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var company = await _dbContext.Companies.FindAsync([id], cancellationToken);
            if (company == null)
            {
                return NotFound();
            }

            _dbContext.Companies.Remove(company);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
    }
}




