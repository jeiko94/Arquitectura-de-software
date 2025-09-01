using TransversalesBackend.Aplicacion.DTOs;
using TransversalesBackend.Aplicacion.Interfaces;
using TransversalesBackend.Domain.Entities;
using TransversalesBackend.Domain.Interfaces;
using TransversalesBackend.Domain.ValueObjects;

namespace TransversalesBackend.Aplicacion.Services
{
    public class ClienteServices : IClienteServices
    {
        private readonly IClienteRepository _clienteRepository ;

        public ClienteServices(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
        public async Task<ClienteDto> CrearClienteAsync(CrearClienteRequest request)
        {
            var correo = new Email(request.Correo);
            var cliente = new Cliente(request.Nombre, request.Apellido, request.Telefono, correo);
        
            await _clienteRepository.CrearAsync(cliente);

            return new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo.ToString()
            };
        }
        public async Task<ClienteDto> ObtenerClientePorIdAsync(int id)
        {
            var cliente = await _clienteRepository.ObtenerClientePorId(id);

            if (cliente == null) 
                throw new ArgumentException("Cliente no encontrado.");

            return new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo.ToString()
            };
        }
        public async Task<IEnumerable<ClienteDto>> ObtenerTodosLosClientesAsync()
        {
            var clientes = await _clienteRepository.ObtenerTodosAsync();

            return clientes.Select(cliente => new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo.ToString()
            });
        }
    }
}
