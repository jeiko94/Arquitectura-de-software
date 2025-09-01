namespace TransversalesBackend.Aplicacion.DTOs
{
    public class PedidoDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string? NombreCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
    }
}
