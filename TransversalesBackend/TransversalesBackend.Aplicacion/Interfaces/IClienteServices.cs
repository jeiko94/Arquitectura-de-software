using TransversalesBackend.Aplicacion.DTOs;

namespace TransversalesBackend.Aplicacion.Interfaces
{
    public interface IClienteServices
    {
        Task<ClienteDto> CrearClienteAsync(CrearClienteRequest request);
        Task<ClienteDto> ObtenerClientePorIdAsync(int id);
        Task<IEnumerable<ClienteDto>> ObtenerTodosLosClientesAsync();
    }
}
