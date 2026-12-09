# CityBike

Backend och tester för CityBike, ett påhittat företag som hyr ut elcyklar. Projektet görs i kursen Test, verifiering och certifiering.

## Krav
- .NET 10 SDK (`dotnet --version`)
- Git

## Kom igång
```bash
git clone https://github.com/sbrindmark/citybikes-grupp.git
cd citybikes-grupp
dotnet test tests/CityBike.Tests
dotnet test tests/CityBike.Api.Tests
```

Testerna startar sin egen instans av API:t och behöver inte att backend körs.

För att köra backend själv:

```bash
dotnet run --project src/CityBike.Api
```

## Struktur
- `src/CityBike.Core`: domänklasser (PriceCalculator, BookingService, TripService)
- `src/CityBike.Api`: Web API
- `tests/CityBike.Tests`: enhetstester (xUnit, Moq)
- `tests/CityBike.Api.Tests`: integrationstester mot API:t
- `docs/`: testplan, teamregler, fynd

## Arbetssätt
Se `docs/teamregler.md`.