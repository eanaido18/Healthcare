namespace Healthcare.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message = "Data not found")
            : base(message)
        {
        }
    }
}
