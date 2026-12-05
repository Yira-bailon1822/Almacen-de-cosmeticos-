using Microsoft.EntityFrameworkCore;
using AlmacenCosmeticos.Models;

namespace AlmacenCosmeticos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cosmetico> Cosmeticos { get; set; }
    }
}