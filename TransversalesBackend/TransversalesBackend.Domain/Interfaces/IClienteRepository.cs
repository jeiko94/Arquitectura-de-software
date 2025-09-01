using TransversalesBackend.Domain.Entities;

namespace TransversalesBackend.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task CrearAsync(Cliente cliente);
        Task<Cliente> ObtenerClientePorId(int id);
        Task<IEnumerable<Cliente>> ObtenerTodosAsync();
    }
}
