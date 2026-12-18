var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/RREG/ENT", (string evt, string dt) =>
    Results.Text(
        "#RREG V3.0\n" +
        $"{evt}|M42|{dt}|0900|59500|O|A\n" +
        $"{evt}|H21|{dt}|0930|44500|U|\n" +
        $"{evt}|K10|{dt}|1000|29500|V|C\n",
        "text/plain"));

app.Run();
