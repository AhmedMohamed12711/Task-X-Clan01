using Microsoft.EntityFrameworkCore;
using Task_X_Clan01.Models.Entities;

namespace Task_X_Clan01.Data
{
    public class ApplicationDbContext : DbContext
    {
  
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

    }
}
