using Microsoft.EntityFrameworkCore;
using AssetManagementSystem.Models;

namespace AssetManagementSystem.Contexts
{
    public class AssetManagementContext : DbContext
    {
        public AssetManagementContext(DbContextOptions<AssetManagementContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetCategory> AssetCategories { get; set; }
        public DbSet<AssetAllocation> AssetAllocations { get; set; }
        public DbSet<IssueType> IssueTypes { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<AuditRequest> AuditRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.Username);
            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<User>(u => u.EmployeeId)
                .HasConstraintName("FK_User_Employee");

            modelBuilder.Entity<Employee>().HasKey(e => e.EmployeeId);

            modelBuilder.Entity<AssetCategory>().HasData(
                new AssetCategory { AssetCategoryId = 1, CategoryName = "Electronics" },
                new AssetCategory { AssetCategoryId = 2, CategoryName = "Furniture" },
                new AssetCategory { AssetCategoryId = 3, CategoryName = "Car" }
            );

            modelBuilder.Entity<IssueType>().HasData(
                new IssueType { IssueTypeId = 1, IssueTypeName = "Malfunction" },
                new IssueType { IssueTypeId = 2, IssueTypeName = "Physical Damage" },
                new IssueType { IssueTypeId = 3, IssueTypeName = "Repair" }
            );
        }
    }
}
