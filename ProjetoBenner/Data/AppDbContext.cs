using Microsoft.EntityFrameworkCore;
using ProjetoBenner.Models;

namespace ProjetoBenner.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<TabPreco> tabpreco { get; set; }
        public DbSet<Tickets> tickets { get; set; }
    }
}
