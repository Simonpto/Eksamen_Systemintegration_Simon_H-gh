using System.Net;
using BookingService.Acl;
using BookingService.Domain;

namespace BookingService.Tests;

public class AclTests
{
    static readonly DateOnly RaceDay = new(2027, 5, 16);

    [Fact]
    public void Valid_record_is_translated_to_domain_model()
    {
        var result = LegacyTranslator.ToTickets("#RREG V3.0\nCPHM|M42|20270516|0900|59500|O|A");

        var ticket = Assert.Single(result);
        Assert.Equal(new RaceTicket("Copenhagen Marathon", Distance.Marathon, new DateTime(2027, 5, 16, 9, 0, 0), 595m, Availability.Open, "A"), ticket);
    }

    [Fact]
    public void Record_with_missing_required_fields_is_skipped()
    {
        var result = LegacyTranslator.ToTickets("CPHM|M42|20270516||59500|O|A\nCPHM|H21|20270516|0930||O|B\nCPHM|M42\nCPHM|K10|20270516|1000|29500|V|C");

        Assert.Equal(Distance.TenKilometres, Assert.Single(result).Distance);
    }

    [Fact]
    public void Missing_optional_wave_becomes_null()
    {
        var result = LegacyTranslator.ToTickets("CPHM|H21|20270516|0930|44500|U|");

        Assert.Null(Assert.Single(result).Wave);
    }

    [Fact]
    public void Changed_status_code_becomes_unknown()
    {
        var result = LegacyTranslator.ToTickets("CPHM|M42|20270516|0900|59500|R|A");

        Assert.Equal(Availability.Unknown, Assert.Single(result).Availability);
    }

    [Fact]
    public void Changed_distance_code_is_skipped()
    {
        var result = LegacyTranslator.ToTickets("CPHM|M42.2|20270516|0900|59500|O|A");

        Assert.Empty(result);
    }

    [Fact]
    public async Task Unknown_race_is_rejected_before_calling_legacy()
    {
        var called = false;
        var adapter = Adapter(() => { called = true; return new HttpResponseMessage(HttpStatusCode.OK); });

        await Assert.ThrowsAsync<UnknownRaceException>(() => adapter.GetTickets("Berlin Marathon", RaceDay));
        Assert.False(called);
    }

    [Fact]
    public async Task Unreachable_legacy_endpoint_throws_unavailable()
    {
        var adapter = Adapter(() => throw new HttpRequestException());

        await Assert.ThrowsAsync<LegacyUnavailableException>(() => adapter.GetTickets("Copenhagen Marathon", RaceDay));
    }

    [Fact]
    public async Task Legacy_server_error_throws_unavailable()
    {
        var adapter = Adapter(() => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        await Assert.ThrowsAsync<LegacyUnavailableException>(() => adapter.GetTickets("Copenhagen Marathon", RaceDay));
    }

    [Fact]
    public async Task Adapter_sends_legacy_codes_and_returns_domain_model()
    {
        HttpRequestMessage? sent = null;
        var adapter = Adapter(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("CPHM|K10|20270516|1000|29500|V|C")
        }, r => sent = r);

        var result = await adapter.GetTickets("Copenhagen Marathon", RaceDay);

        Assert.Equal("/RREG/ENT?evt=CPHM&dt=20270516", sent!.RequestUri!.PathAndQuery);
        Assert.Equal(Availability.Waitlist, Assert.Single(result).Availability);
    }

    static LegacyRaceRegistryAdapter Adapter(Func<HttpResponseMessage> respond, Action<HttpRequestMessage>? inspect = null) =>
        new(new HttpClient(new FakeHandler(respond, inspect)) { BaseAddress = new Uri("http://legacy") });

    class FakeHandler(Func<HttpResponseMessage> respond, Action<HttpRequestMessage>? inspect) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            inspect?.Invoke(request);
            return Task.FromResult(respond());
        }
    }
}
