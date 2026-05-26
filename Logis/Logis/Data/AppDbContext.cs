using Logis.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Logis.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Service> Services { get; set; }

       
        
    }
}