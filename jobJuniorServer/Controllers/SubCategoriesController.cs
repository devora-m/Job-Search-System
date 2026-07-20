using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubCategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SubCategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubCategory>>> GetAll()
    {
        return await _context.SubCategories.Include(sc => sc.Category).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SubCategory>> GetById(int id)
    {
        var sub = await _context.SubCategories
            .Include(sc => sc.Category)
            .FirstOrDefaultAsync(sc => sc.Id == id);
        if (sub == null) return NotFound();
        return sub;
    }

    [HttpGet("byCategory/{categoryId}")]
    public async Task<ActionResult<IEnumerable<SubCategory>>> GetByCategory(int categoryId)
    {
        return await _context.SubCategories
            .Where(sc => sc.CategoryId == categoryId)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<SubCategory>> Create(SubCategory subCategory)
    {
        _context.SubCategories.Add(subCategory);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = subCategory.Id }, subCategory);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SubCategory subCategory)
    {
        if (id != subCategory.Id) return BadRequest();
        _context.Entry(subCategory).State = EntityState.Modified;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.SubCategories.Any(sc => sc.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sub = await _context.SubCategories.FindAsync(id);
        if (sub == null) return NotFound();
        _context.SubCategories.Remove(sub);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
