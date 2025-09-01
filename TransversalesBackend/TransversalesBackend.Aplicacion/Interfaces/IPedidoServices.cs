using TransversalesBackend.Aplicacion.DTOs;

namespace TransversalesBackend.Aplicacion.Interfaces
{
    public interface IPedidoServices
    {
        Task<PedidoDto> CrearPedidoAsync(int clienteId, decimal total);
        Task<IEnumerable<PedidoDto>> ObtenerPedidosPorClienteIdAsync(int clienteId);
    }
}
