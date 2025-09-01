using Microsoft.EntityFrameworkCore;
using TransversalesBackend.Domain.Entities;

namespace TransversalesBackend.Infraestructura.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            :base(options)
        {
        }

        public DbSet<Cliente> ClientesTransversales { get; set; }
        public DbSet<Pedido> PedidosTransversales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
