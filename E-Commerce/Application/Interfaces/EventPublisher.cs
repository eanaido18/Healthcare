using E_Commerce.Application.Interfaces;

namespace E_Commerce.Infrastructure;

public class EventPublisher : IEventPublisher
{
    public void Publish<T>(T @event)
    {
        Console.WriteLine($"EVENT: {@event}");
    }
}
