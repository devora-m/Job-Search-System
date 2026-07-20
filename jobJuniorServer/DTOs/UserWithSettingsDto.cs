namespace jobJuniorServer.DTOs;

public class UserWithSettingsDto
{
    public UserDto User { get; set; } = null!;
    public List<UserSettingDto> UserSettings { get; set; } = new();
}
