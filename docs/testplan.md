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

| Nivå | Var | Vad som testas |
|---|---|---|
| Enhetstest | `tests/CityBike.Tests` | Affärsregler isolerat. Beroenden mockas med Moq (`IBikeRepository`, `IUnlockClient`, `ITripRepository`, `IPaymentClient`, `IClock`). T1–T6 för `TripService` bygger på `TripServiceTestBase`. |
| Integrationstest (komponent) | `TripServiceIntegrationTests.cs` | `TripService` tillsammans med riktig `InMemoryTripRepository` och `PriceCalculator`. |
| Integrationstest (API) | `tests/CityBike.Api.Tests` | HTTP-anrop mot endpoints via `WebApplicationFactory`: statuskoder och svar för `/api/price`, `/api/bikes/{id}` och `/api/admin/customers`. |
| Statisk kodanalys | `Directory.Build.props`, `.editorconfig` | Analysatorer körs vid bygge. Fynd dokumenteras i `docs/kodanalys.md`. |
| Kodtäckning | coverlet | Mäts före och efter nya tester för att visa vad som saknar täckning. |

## 4. Testmiljö och verktyg
.NET 10, xUnit, Moq, `WebApplicationFactory` (Microsoft.AspNetCore.Mvc.Testing), coverlet för kodtäckning och .NET-analysatorer för statisk kodanalys. Allt körs lokalt enligt README.

## 5. Risker

| Risk | Konsekvens | Hur den täcks |
|---|---|---|
| Fel pris vid gränsvärden (0, 59, 60, 61, 1080 s) | Kunden debiteras fel belopp | T3, gränsvärdestester |
| Kunden debiteras flera gånger | Ekonomisk skada, förlorat förtroende | T4 |
| Resan sparas fast betalningen misslyckas | Förlorad intäkt, resan kan inte debiteras igen | T5 (se `docs/fynd.md`, fynd 1, åtgärdat) |
| Sluttid före starttid | Negativ tid ger fel eller krasch | T6, klockan styrs med mockad `IClock` |
| Obehörig åtkomst till kunddata | Personuppgiftsincident | API-test som kräver `X-Api-Key` |
| Upplåsning misslyckas eller låg batterinivå | Kund får cykel som inte fungerar | Enhetstester för `BookingService` |
| Dold kodkvalitetsbrist (t.ex. i `TripLogger`) | Krasch eller tysta fel i drift | Statisk kodanalys |

## 6. GDPR

## 7. CE och Cyber Resilience Act

## 8. Start- och slutkriterier
- **Start:** koden bygger och `main` är uppdaterad (`git pull`) innan ny gren skapas.
- **Slut:** alla tester i `CityBike.Tests` och `CityBike.Api.Tests` är gröna, fynd från statisk kodanalys är åtgärdade eller motiverade, och varje pull request är granskad av minst en annan gruppmedlem innan merge.
