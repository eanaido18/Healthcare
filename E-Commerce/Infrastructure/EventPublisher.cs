using E_Commerce.Application.Interfaces;

namespace E_Commerce.Infrastructure
{
    public class ConsoleEventPublisher : IEventPublisher
    {
        public void Publish<T>(T evt)
        {
            Console.WriteLine($"EVENT: {evt}");
        }
    }

}
