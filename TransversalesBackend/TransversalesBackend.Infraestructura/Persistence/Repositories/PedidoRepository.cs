using Microsoft.EntityFrameworkCore;
using TransversalesBackend.Domain.Entities;

namespace TransversalesBackend.Infraestructura.Persistence.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CrearAsync(Pedido pedido)
        {
            _context.PedidosTransversales.Add(pedido);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Pedido>> ObtenerPorClienteIdAsync(int clienteId)
        {
            return await _context.PedidosTransversales
                .Where(p => p.ClienteId == clienteId)
                .ToListAsync();
        }
    }
}
