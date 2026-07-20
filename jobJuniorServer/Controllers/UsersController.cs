using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Data;
using jobJuniorServer.Models;
using jobJuniorServer.DTOs;

namespace jobJuniorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    private static UserWithSettingsDto MapToDto(User user) => new()
    {
        User = new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CVPath = user.CVPath
        },
        UserSettings = user.UserSettings.Select(s => new UserSettingDto
        {
            Id = s.Id,
            UserId = s.UserId,
            CategoryId = s.CategoryId
        }).ToList()
    };

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserWithSettingsDto>>> GetAll()
    {
        var users = await _context.Users
            .Include(u => u.UserSettings)
            .ToListAsync();

        return users.Select(MapToDto).ToList();
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserWithSettingsDto>> GetById(int id)
    {
        var user = await _context.Users
            .Include(u => u.UserSettings)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return MapToDto(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserWithSettingsDto>> Create(CreateUserWithSettingsDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict("כתובת האימייל כבר קיימת במערכת.");

        var user = new User
        {
            Name = dto.Name,
            Password = dto.Password,
            Email = dto.Email,
            CVPath = dto.CVPath
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        foreach (var settingDto in dto.UserSettings)
        {
            _context.UserSettings.Add(new UserSetting
            {
                UserId = user.Id,
                CategoryId = settingDto.CategoryId
            });
        }
        await _context.SaveChangesAsync();

        var created = await _context.Users
            .Include(u => u.UserSettings)
            .FirstAsync(u => u.Id == user.Id);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, MapToDto(created));
    }
    // POST: api/users/login
    [HttpPost("login")]
    public async Task<ActionResult<UserWithSettingsDto>> Login(LoginDto dto)
    {
        var user = await _context.Users
            .Include(u => u.UserSettings)
            .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);

        if (user == null) return Unauthorized("אימייל או סיסמה שגויים");

        return MapToDto(user);
    }
    // PUT: api/users/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateUserWithSettingsDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Name = dto.Name;
        user.Email = dto.Email;
        if (dto.CVPath != null)
            user.CVPath = dto.CVPath;
        if (!string.IsNullOrEmpty(dto.NewPassword))
            user.Password = dto.NewPassword;

        // מחיקת הגדרות קיימות והוספת החדשות
        var existingSettings = _context.UserSettings.Where(us => us.UserId == id);
        _context.UserSettings.RemoveRange(existingSettings);

        foreach (var settingDto in dto.UserSettings)
        {
            _context.UserSettings.Add(new UserSetting
            {
                UserId = id,
                CategoryId = settingDto.CategoryId
            });
        }

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Users.Any(u => u.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        // UserSettings נמחקים אוטומטית (CASCADE)
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}