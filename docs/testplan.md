# Testplan – CityBike

## 1. Syfte och omfattning
Testplanen beskriver hur backend för CityBike (uthyrning av elcyklar) verifieras: vilka testnivåer som används var, vilka risker testerna täcker och vilka regelverk som påverkar systemet. Driftsättning, prestandatest, riktig betalleverantör och cykelns hårdvara ingår inte.

## 2. Testobjekt
- `PriceCalculator` – pris per påbörjad minut, startavgift och maxtak
- `BookingService` – bokning och upplåsning av cykel
- `TripService` – avsluta resa, prissätta och debitera kund
- Validerare och hjälpklasser (`AgeValidator`, `EmailValidator`, `ReceiptHelper`, `TripLogger`)
- Web API (`CityBike.Api`) – endpoints för pris, cykel och admin

## 3. Testnivåer

## 4. Testmiljö och verktyg
.NET 10, xUnit, Moq, `WebApplicationFactory` (Microsoft.AspNetCore.Mvc.Testing), coverlet för kodtäckning och .NET-analysatorer för statisk kodanalys. Allt körs lokalt enligt README.

## 5. Risker

## 6. GDPR

## 7. CE och Cyber Resilience Act

## 8. Start- och slutkriterier
- **Start:** koden bygger och `main` är uppdaterad (`git pull`) innan ny gren skapas.
- **Slut:** alla tester i `CityBike.Tests` och `CityBike.Api.Tests` är gröna, fynd från statisk kodanalys är åtgärdade eller motiverade, och varje pull request är granskad av minst en annan gruppmedlem innan merge.
