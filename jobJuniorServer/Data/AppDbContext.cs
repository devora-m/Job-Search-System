using Microsoft.EntityFrameworkCore;
using jobJuniorServer.Models;

namespace jobJuniorServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Employer> Employers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<SubCategory> SubCategories { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobCategory> JobCategories { get; set; }
    public DbSet<UserSetting> UserSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // JobCategory - מפתח מורכב
        modelBuilder.Entity<JobCategory>()
            .HasKey(jc => new { jc.JobId, jc.SubCategoryId });

        // Job -> Employer
        modelBuilder.Entity<Job>()
            .HasOne(j => j.Employer)
            .WithMany(e => e.Jobs)
            .HasForeignKey(j => j.EmployerId);

        // SubCategory -> Category
        modelBuilder.Entity<SubCategory>()
            .HasOne(sc => sc.Category)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(sc => sc.CategoryId);

        // JobCategory -> Job
        modelBuilder.Entity<JobCategory>()
            .HasOne(jc => jc.Job)
            .WithMany(j => j.JobCategories)
            .HasForeignKey(jc => jc.JobId);

        // JobCategory -> SubCategory
        modelBuilder.Entity<JobCategory>()
            .HasOne(jc => jc.SubCategory)
            .WithMany(sc => sc.JobCategories)
            .HasForeignKey(jc => jc.SubCategoryId);

        // UserSetting -> User
        modelBuilder.Entity<UserSetting>()
            .HasOne(us => us.User)
            .WithMany(u => u.UserSettings)
            .HasForeignKey(us => us.UserId);

        // UserSetting -> Category
        modelBuilder.Entity<UserSetting>()
            .HasOne(us => us.Category)
            .WithMany(c => c.UserSettings)
            .HasForeignKey(us => us.CategoryId);

        // JobStatus כ-string בDB
        modelBuilder.Entity<Job>()
            .Property(j => j.Status)
            .HasConversion<string>();

        // Email ייחודי למשתמש
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
