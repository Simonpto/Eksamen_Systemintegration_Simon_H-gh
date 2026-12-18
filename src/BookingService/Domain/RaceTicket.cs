namespace BookingService.Domain;

public enum Distance { Marathon, HalfMarathon, TenKilometres }

public enum Availability { Open, SoldOut, Waitlist, Unknown }

public record RaceTicket(string Race, Distance Distance, DateTime StartsAt, decimal PriceDkk, Availability Availability, string? Wave);

public interface IRaceRegistry
{
    Task<IReadOnlyList<RaceTicket>> GetTickets(string race, DateOnly date);
}
