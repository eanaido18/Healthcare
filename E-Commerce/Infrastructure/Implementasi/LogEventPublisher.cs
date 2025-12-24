using E_Commerce.Application.Interfaces;

namespace E_Commerce.Infrastructure.Implementasi
{
    public class LogEventPublisher : IEventPublisher
    {
        private readonly ILogger<LogEventPublisher> _logger;

        public LogEventPublisher(ILogger<LogEventPublisher> logger)
        {
            _logger = logger;
        }

        public void Publish<T>(T @event)
        {
            _logger.LogInformation(
                "Event published: {EventType} | Payload: {@Event}",
                typeof(T).Name,
                @event);
        }
    }

}
