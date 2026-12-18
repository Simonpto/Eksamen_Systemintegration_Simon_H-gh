namespace BookingService.Acl;

public class LegacyUnavailableException(Exception? inner = null)
    : Exception("The legacy race registry is unavailable", inner);

public class UnknownRaceException(string race)
    : Exception($"Unknown race: {race}");
