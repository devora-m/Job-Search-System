namespace jobJuniorServer.Models;

public class JobCategory
{
    public int JobId { get; set; }
    public int SubCategoryId { get; set; }

    public Job Job { get; set; } = null!;
    public SubCategory SubCategory { get; set; } = null!;
}
