using TransversalesBackend.Domain.ValueObjects;

namespace TransversalesBackend.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string? Nombre { get; private set; }
        public string? Apellido { get; private set; }
        public string? Telefono { get; private set; }
        public Email Correo { get; private set; }

        //Constuctor invalido para evitar instancias invalidas
        private Cliente() { }

        public Cliente(string nombre, string apellido, string telefono, Email correo)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(apellido)) throw new ArgumentException("El apellido no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(telefono)) throw new ArgumentException("El telelfono no puede estar vacío.");

            Nombre = nombre;
            Apellido = apellido;
            Telefono = telefono;
            Correo = correo;
        }
    }
}
