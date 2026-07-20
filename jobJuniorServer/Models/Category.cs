namespace jobJuniorServer.Models;

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
    public ICollection<UserSetting> UserSettings { get; set; } = new List<UserSetting>();
}
