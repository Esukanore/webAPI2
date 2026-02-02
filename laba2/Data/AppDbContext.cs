using laba2.Models;
using Microsoft.EntityFrameworkCore;

namespace laba2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Calculation> Calculations { get; set; }
    }
}
