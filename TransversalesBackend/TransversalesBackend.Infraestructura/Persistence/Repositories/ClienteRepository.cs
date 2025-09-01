using Microsoft.EntityFrameworkCore;
using TransversalesBackend.Domain.Entities;
using TransversalesBackend.Domain.Interfaces;

namespace TransversalesBackend.Infraestructura.Persistence.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CrearAsync(Cliente cliente)
        {
            _context.ClientesTransversales.Add(cliente);
            await _context.SaveChangesAsync();
        }
        public async Task<Cliente> ObtenerClientePorId(int id)
        {
            return await _context.ClientesTransversales.FindAsync(id);
        }
        public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
        {
            return await _context.ClientesTransversales.ToListAsync();
        }
    }
}
