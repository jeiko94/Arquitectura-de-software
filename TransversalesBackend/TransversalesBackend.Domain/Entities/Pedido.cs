namespace TransversalesBackend.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public Cliente? Cliente { get; private set; }
        public DateTime FechaPedido { get; private set; }
        public decimal Total {  get; private set; }

        private Pedido() { }

        public Pedido(int clienteId, decimal total)
        {
            if (total <= 0) throw new ArgumentException("El total debe ser mayor a cero.");

            ClienteId = clienteId;
            FechaPedido = DateTime.UtcNow;
            Total = total;
        }
    }
}
