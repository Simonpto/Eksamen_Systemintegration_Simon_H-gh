using System.Text.Json.Serialization;
using BookingService.Acl;
using BookingService.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHttpClient<IRaceRegistry, LegacyRaceRegistryAdapter>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["LegacyRaceRegistry:Url"]!);
    c.Timeout = TimeSpan.FromSeconds(3);
});

var app = builder.Build();

app.MapGet("/tickets", async (string race, DateOnly date, IRaceRegistry registry) =>
{
    try
    {
        return Results.Ok(await registry.GetTickets(race, date));
    }
    catch (UnknownRaceException e)
    {
        return Results.BadRequest(e.Message);
    }
    catch (LegacyUnavailableException)
    {
        return Results.Problem("Race tickets are temporarily unavailable", statusCode: 503);
    }
});

app.Run();
