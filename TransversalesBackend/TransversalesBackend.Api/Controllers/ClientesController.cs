using Microsoft.AspNetCore.Mvc;
using TransversalesBackend.Aplicacion.DTOs;
using TransversalesBackend.Aplicacion.Interfaces;
using TransversalesBackend.Aplicacion.Services;

namespace TransversalesBackend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController :ControllerBase
    {
        private readonly IClienteServices _clienteServices;

        public ClientesController(IClienteServices clienteServices)
        {
            _clienteServices = clienteServices;
        }

        [HttpPost]
        public async Task<IActionResult> CrearCliente([FromBody] CrearClienteRequest request)
        {
            var cliente = await _clienteServices.CrearClienteAsync(request);
            return CreatedAtAction(nameof(ObtenerClientePorId), new { id = cliente.Id }, cliente);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerClientePorId(int id)
        {
            var cliente = await _clienteServices.ObtenerClientePorIdAsync(id);
            return Ok(cliente);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodosLosClientes()
        {
            var clientes = await _clienteServices.ObtenerTodosLosClientesAsync();
            return Ok(clientes);
        }
    }
}
