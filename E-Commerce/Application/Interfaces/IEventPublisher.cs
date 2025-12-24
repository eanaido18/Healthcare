namespace E_Commerce.Application.Interfaces;

public interface IEventPublisher
{
    void Publish<T>(T @event);
}
