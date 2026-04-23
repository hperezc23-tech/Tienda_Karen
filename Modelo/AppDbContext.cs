using Microsoft.EntityFrameworkCore;
using Tienda_Karen.Modelo;

namespace Tienda_Karen.Modelo
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TiendaKaren> Tienda_Karen { get; set; } = null!;
    }
}
