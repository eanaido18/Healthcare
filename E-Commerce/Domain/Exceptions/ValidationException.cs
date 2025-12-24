using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Exceptions
{
    public class ValidationExceptionOrder : Exception
    {
        public IReadOnlyList<StockError> Errors { get; }

        public ValidationExceptionOrder(List<StockError> errors)
            : base("Validation failed")
        {
            Errors = errors;
        }
    }
}
