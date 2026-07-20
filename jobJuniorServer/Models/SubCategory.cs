namespace jobJuniorServer.Models;

public class SubCategory
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;

    public Category Category { get; set; } = null!;
    public ICollection<JobCategory> JobCategories { get; set; } = new List<JobCategory>();
}
