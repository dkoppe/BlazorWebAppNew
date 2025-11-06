using BlazorWebAppNew.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebAppNew.Data
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext(DbContextOptions<EmployeeDBContext> options) : base(options)
        {
            
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Add any custom configurations or seed data here if needed
        }
    }

}

