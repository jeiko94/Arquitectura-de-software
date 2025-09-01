using TransversalesBackend.Domain.Entities;

namespace TransversalesBackend.Infraestructura.Persistence
{
    public interface IPedidoRepository
    {
        Task CrearAsync(Pedido pedido);
        Task<IEnumerable<Pedido>> ObtenerPorClienteIdAsync(int clienteId);
    }
}
