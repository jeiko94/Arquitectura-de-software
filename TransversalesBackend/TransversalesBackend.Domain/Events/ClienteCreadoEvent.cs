namespace TransversalesBackend.Domain.Events
{
    public class ClienteCreadoEvent
    {
        public int ClienteId { get; }
        public string? Nombre { get; }
        public string? Apellido { get; }
        public DateTime FechaCreacion { get; }

        public ClienteCreadoEvent(int clienteId, string nombre, string apellido)
        {
            ClienteId = clienteId;
            Nombre = nombre;
            Apellido = apellido;
            FechaCreacion = DateTime.UtcNow;
        }
    }
}
