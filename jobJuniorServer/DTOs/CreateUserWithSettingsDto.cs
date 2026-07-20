namespace jobJuniorServer.DTOs;

public class CreateUserWithSettingsDto
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CVPath { get; set; }
    public List<UserSettingDto> UserSettings { get; set; } = new();
}
