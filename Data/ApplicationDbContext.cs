using EmployeeAdminPortal1.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace EmployeeAdminPortal1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Employees> Employees { get; set; }

    }

}
