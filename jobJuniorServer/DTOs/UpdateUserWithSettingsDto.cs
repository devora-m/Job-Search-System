namespace jobJuniorServer.DTOs;

public class UpdateUserWithSettingsDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CVPath { get; set; }
    public string? NewPassword { get; set; }
    public List<UserSettingDto> UserSettings { get; set; } = new();
}
