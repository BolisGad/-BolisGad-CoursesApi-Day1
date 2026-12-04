using CoursesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(c =>
            {
                c.Property(x => x.Crs_name).HasMaxLength(50);
                c.Property(x => x.crs_desc).HasMaxLength(150);
            });

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Department>().HasData(
                new Department { stID = 1, Name = "SD" },
                new Department { stID = 2, Name = "Networks" },
                new Department { stID = 3, Name = "AI" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Crs_name = "C#", crs_desc = "C# fundamentals", Duration = 40, DepartmentID = 1 },
                new Course { ID = 2, Crs_name = "SQL", crs_desc = "SQL Server basics", Duration = 30, DepartmentID = 1 },
                new Course { ID = 3, Crs_name = "ASP.NET", crs_desc = "Web API with ASP.NET Core", Duration = 50, DepartmentID = 1 },
                new Course { ID = 4, Crs_name = "CCNA", crs_desc = "Cisco networking basics", Duration = 45, DepartmentID = 2 },
                new Course { ID = 5, Crs_name = "Python", crs_desc = "Python for machine learning", Duration = 35, DepartmentID = 3 }
            );
        }
    }
}
