namespace Healthcare.Application.Interfaces
{
    public interface IClock
    {
        DateTime Now { get; }
    }

    public class SystemClock : IClock
    {
        public DateTime Now => DateTime.UtcNow;
    }

    public class FakeClock : IClock
    {
        public DateTime Now { get; set; }
    }

}
