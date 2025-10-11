using EmployeeAdminPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        // constructor (ctor)
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        // property (prop)
        public DbSet<Employee> Employees { get; set; }

    }
}
