# Testplan – CityBike

## 1. Syfte och omfattning
Beskriver hur backend för CityBike verifieras, vilka risker testerna täcker och vilka regelverk som gäller. Driftsättning, prestanda, riktig betalleverantör och cykelns hårdvara ingår inte.

## 2. Testobjekt
`PriceCalculator`, `BookingService`, `TripService`, validerare/hjälpklasser samt Web API:t (`CityBike.Api`).

## 3. Testnivåer

| Nivå | Var | Vad som testas |
|---|---|---|
| Enhetstest | `tests/CityBike.Tests` | Affärsregler isolerat, beroenden mockade med Moq. T1–T6 bygger på `TripServiceTestBase`. |
| Integrationstest (komponent) | `TripServiceIntegrationTests.cs` | `TripService` med riktig `InMemoryTripRepository`. |
| Integrationstest (API) | `tests/CityBike.Api.Tests` | HTTP-anrop mot endpoints via `WebApplicationFactory`. |
| Statisk kodanalys | `Directory.Build.props`, `.editorconfig` | Fynd i `docs/kodanalys.md`. |
| Kodtäckning | coverlet | Mäts före och efter nya tester. |

## 4. Testmiljö och verktyg
.NET 10, xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing och coverlet. Körs lokalt enligt README.

## 5. Risker

| Risk | Hur den täcks |
|---|---|
| Fel pris vid gränsvärden (0, 59, 60, 61, 1080 s) | T3 |
| Kunden debiteras flera gånger | T4 |
| Resan sparas fast betalningen misslyckas | T5 (fynd 1 i `docs/fynd.md`, åtgärdat) |
| Sluttid före starttid | T6, mockad `IClock` |
| Obehörig åtkomst till kunddata | API-test med `X-Api-Key` |

## 6. GDPR
Systemet behandlar namn, e-post, födelsedatum, resor kopplade till kund-id och betalningar.
- Tester använder bara påhittade uppgifter.
- Admin-endpointen kräver API-nyckel (testat), men nyckeln är hårdkodad och ska flyttas till säker konfiguration.
- Endpoints ska bara returnera nödvändiga uppgifter (uppgiftsminimering).
- `TripLogger` loggar kundnamn – loggar med personuppgifter ska begränsas och gallras.

## 7. CE och Cyber Resilience Act
- **CE:** elcykeln omfattas av maskinregler (EN 15194), EMC-direktivet och, vid trådlöst lås, radioutrustningsdirektivet. Mjukvaran styr produkten via `IUnlockClient`, som testas med mock.
- **CRA:** uppkopplad cykel med backend är en produkt med digitala element. Krav: inga hårdkodade nycklar, skydd mot obehörig åtkomst, sårbarhetshantering och säkerhetsuppdateringar. Statisk analys och åtkomsttester är vårt bidrag.

## 8. Start- och slutkriterier
- **Start:** `main` hämtad med `git pull` och koden bygger.
- **Slut:** alla tester gröna, kodanalysfynd åtgärdade eller motiverade och varje pull request granskad av en annan gruppmedlem.
