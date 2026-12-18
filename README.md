# Marathon tickets – anti-corruption layer

Start the legacy race registry and the booking service in two terminals:

    dotnet run --project src/LegacyRaceRegistry
    dotnet run --project src/BookingService

Try it:

    curl "http://localhost:5000/tickets?race=Copenhagen%20Marathon&date=2027-05-16"

Run the tests:

    dotnet test

Stop LegacyRaceRegistry and call the endpoint again to see the 503 response.
