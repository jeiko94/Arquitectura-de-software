using Microsoft.AspNetCore.Mvc;
using TransversalesBackend.Aplicacion.DTOs;
using TransversalesBackend.Aplicacion.Interfaces;

namespace TransversalesBackend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoServices _pedidoService;

        public PedidosController(IPedidoServices pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] PedidoDto request)
        {
            var pedido = await _pedidoService.CrearPedidoAsync(request.ClienteId, request.Total);
            return CreatedAtAction(nameof(ObtenerPedidosPorClienteId), new { clienteId = pedido.ClienteId }, pedido);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> ObtenerPedidosPorClienteId(int clienteId)
        {
            var pedidos = await _pedidoService.ObtenerPedidosPorClienteIdAsync(clienteId);
            return Ok(pedidos);
        }
    }
}