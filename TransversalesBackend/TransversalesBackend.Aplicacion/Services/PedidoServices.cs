using TransversalesBackend.Aplicacion.DTOs;
using TransversalesBackend.Aplicacion.Interfaces;
using TransversalesBackend.Domain.Entities;
using TransversalesBackend.Infraestructura.Persistence;

namespace TransversalesBackend.Aplicacion.Services
{
    public class PedidoServices : IPedidoServices
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoServices(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }
        public async Task<PedidoDto> CrearPedidoAsync(int clienteId, decimal total)
        {
            var pedido = new Pedido(clienteId, total);

            await _pedidoRepository.CrearAsync(pedido);

            return new PedidoDto
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                FechaPedido = pedido.FechaPedido,
                Total = total
            };
           
        }
        public async Task<IEnumerable<PedidoDto>> ObtenerPedidosPorClienteIdAsync(int clienteId)
        {
            var pedidos = await _pedidoRepository.ObtenerPorClienteIdAsync(clienteId);

            return pedidos.Select(pedido => new PedidoDto
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                FechaPedido = pedido.FechaPedido,
                Total = pedido.Total
            });
        }
    }
}
