namespace jobJuniorServer.Models;

public enum JobStatus
{
    Draft,
    Active,
    Closed
}

public class Job
{
    public int Id { get; set; }
    public int EmployerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    public string? AdditionalDescription { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Draft;

    public Employer Employer { get; set; } = null!;
    public ICollection<JobCategory> JobCategories { get; set; } = new List<JobCategory>();
}
