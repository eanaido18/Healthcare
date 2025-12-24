namespace Healthcare.Application.Contracts
{
    //public class AvailabilitySlotDto
    //{
    //    public DateTime Start { get; init; }
    //    public DateTime End { get; init; }
    //}
    public record AvailabilitySlotDto(
    DateTime Start,
    DateTime End
    );
}
