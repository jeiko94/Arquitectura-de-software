namespace TransversalesBackend.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string mesagge)
            : base(mesagge) { }
    }
}
