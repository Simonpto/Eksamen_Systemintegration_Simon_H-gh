using BookingService.Domain;

namespace BookingService.Acl;

public class LegacyRaceRegistryAdapter(HttpClient http) : IRaceRegistry
{
    public async Task<IReadOnlyList<RaceTicket>> GetTickets(string race, DateOnly date)
    {
        var url = $"/RREG/ENT?evt={LegacyTranslator.ToLegacyRace(race)}&dt={LegacyTranslator.ToLegacyDate(date)}";
        try
        {
            var response = await http.GetAsync(url);
            if (!response.IsSuccessStatusCode) throw new LegacyUnavailableException();
            return LegacyTranslator.ToTickets(await response.Content.ReadAsStringAsync());
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            throw new LegacyUnavailableException(e);
        }
    }
}
