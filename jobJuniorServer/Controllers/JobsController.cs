using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _context;

    public JobsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Job>>> GetAll()
    {
        return await _context.Jobs
            .Include(j => j.Employer)
            .Include(j => j.JobCategories)
                .ThenInclude(jc => jc.SubCategory)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Job>> GetById(int id)
    {
        var job = await _context.Jobs
            .Include(j => j.Employer)
            .Include(j => j.JobCategories)
                .ThenInclude(jc => jc.SubCategory)
            .FirstOrDefaultAsync(j => j.Id == id);
        if (job == null) return NotFound();
        return job;
    }

    [HttpGet("byEmployer/{employerId}")]
    public async Task<ActionResult<IEnumerable<Job>>> GetByEmployer(int employerId)
    {
        return await _context.Jobs
            .Where(j => j.EmployerId == employerId)
            .Include(j => j.JobCategories)
                .ThenInclude(jc => jc.SubCategory)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Job>> Create(Job job)
    {
        job.UploadDate = DateTime.UtcNow;
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Job job)
    {
        if (id != job.Id) return BadRequest();
        _context.Entry(job).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Jobs.Any(j => j.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return NotFound();
        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
