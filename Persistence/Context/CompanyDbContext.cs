using EFCore_Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Demo.Persistence.Context
{
    public class CompanyDbContext : DbContext
    {
        public CompanyDbContext(DbContextOptions<CompanyDbContext> options) : base(options) { }

        public DbSet<EmployeeTest> EmployeesTest => Set<EmployeeTest>();

        public DbSet<DemoEmployee> DemoEmployees => Set<DemoEmployee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<EmployeeTest>()
            //    .HasKey(e => new { e.EmployeeID, e.Salary }); // specify your intended key property, use this approach for composite keys

            //modelBuilder.Entity<EmployeeTest>().HasNoKey(); // if no key

            //modelBuilder.Entity<EmployeeTest>().Property(e => e.Salary).HasPrecision(10, 2);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmployeeTest>().HasData(
                new EmployeeTest
                {
                    EmployeeID = 1,
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Salary = 75000.50m,
                    JoiningDate = new DateTime(2022, 01, 15),
                    Department = "HR",
                    Gender = "Female"
                },
                new EmployeeTest
                {
                    EmployeeID = 2,
                    FirstName = "Bob",
                    LastName = "Smith",
                    Salary = 82000.00m,
                    JoiningDate = new DateTime(2021, 06, 10),
                    Department = "IT",
                    Gender = "Male"
                }
            );
        }
    }
}
