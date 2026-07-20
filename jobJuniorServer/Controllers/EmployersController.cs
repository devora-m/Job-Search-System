using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployersController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employer>>> GetAll()
    {
        return await _context.Employers.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Employer>> GetById(int id)
    {
        var employer = await _context.Employers.FindAsync(id);
        if (employer == null) return NotFound();
        return employer;
    }

    [HttpPost]
    public async Task<ActionResult<Employer>> Create(Employer employer)
    {
        _context.Employers.Add(employer);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = employer.Id }, employer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Employer employer)
    {
        if (id != employer.Id) return BadRequest();
        _context.Entry(employer).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Employers.Any(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employer = await _context.Employers.FindAsync(id);
        if (employer == null) return NotFound();
        _context.Employers.Remove(employer);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
