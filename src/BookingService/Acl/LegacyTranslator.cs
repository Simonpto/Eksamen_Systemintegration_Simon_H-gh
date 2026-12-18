using System.Globalization;
using BookingService.Domain;

namespace BookingService.Acl;

public static class LegacyTranslator
{
    static readonly Dictionary<string, string> ToCode = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Copenhagen Marathon"] = "CPHM",
        ["Aarhus Marathon"] = "AARM",
        ["Odense Marathon"] = "ODEM"
    };

    static readonly Dictionary<string, string> ToName = ToCode.ToDictionary(r => r.Value, r => r.Key);

    static readonly Dictionary<string, Distance> Distances = new()
    {
        ["M42"] = Distance.Marathon,
        ["H21"] = Distance.HalfMarathon,
        ["K10"] = Distance.TenKilometres
    };

    public static string ToLegacyRace(string name) =>
        ToCode.TryGetValue(name, out var code) ? code : throw new UnknownRaceException(name);

    public static string ToLegacyDate(DateOnly date) => date.ToString("yyyyMMdd");

    public static IReadOnlyList<RaceTicket> ToTickets(string body) =>
        body.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !line.StartsWith('#'))
            .Select(ToTicket)
            .OfType<RaceTicket>()
            .ToList();

    static RaceTicket? ToTicket(string line)
    {
        var f = line.Split('|');
        if (f.Length < 6) return null;
        if (!ToName.TryGetValue(f[0], out var race) || !Distances.TryGetValue(f[1], out var distance)) return null;
        if (!DateTime.TryParseExact(f[2] + f[3], "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startsAt)) return null;
        if (!int.TryParse(f[4], out var priceOre)) return null;
        var wave = f.Length > 6 && f[6] != "" ? f[6] : null;
        return new RaceTicket(race, distance, startsAt, priceOre / 100m, ToAvailability(f[5]), wave);
    }

    static Availability ToAvailability(string code) => code switch
    {
        "O" => Availability.Open,
        "U" => Availability.SoldOut,
        "V" => Availability.Waitlist,
        _ => Availability.Unknown
    };
}
