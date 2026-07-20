using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserSettingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public UserSettingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("byUser/{userId}")]
    public async Task<ActionResult<IEnumerable<UserSetting>>> GetByUser(int userId)
    {
        return await _context.UserSettings
            .Where(us => us.UserId == userId)
            .Include(us => us.Category)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<UserSetting>> Create(UserSetting setting)
    {
        _context.UserSettings.Add(setting);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByUser), new { userId = setting.UserId }, setting);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var setting = await _context.UserSettings.FindAsync(id);
        if (setting == null) return NotFound();
        _context.UserSettings.Remove(setting);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
