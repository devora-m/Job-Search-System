using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Admin>>> GetAll()
    {
        return await _context.Admins.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Admin>> GetById(int id)
    {
        var admin = await _context.Admins.FindAsync(id);
        if (admin == null) return NotFound();
        return admin;
    }

    [HttpPost]
    public async Task<ActionResult<Admin>> Create(Admin admin)
    {
        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = admin.Id }, admin);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Admin admin)
    {
        if (id != admin.Id) return BadRequest();
        _context.Entry(admin).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Admins.Any(a => a.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var admin = await _context.Admins.FindAsync(id);
        if (admin == null) return NotFound();
        _context.Admins.Remove(admin);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
