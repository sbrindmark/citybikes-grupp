# Testplan – CityBike

## 1. Syfte och omfattning

Beskriver hur backend för CityBike verifieras, vilka risker testerna täcker och vilka regelverk som gäller. Driftsättning, prestanda, riktig betalleverantör och cykelns hårdvara ingår inte.

## 2. Testobjekt

`PriceCalculator`, `BookingService`, `TripService`, validerare/hjälpklasser samt Web API:t (`CityBike.Api`).

## 3. Testnivåer

| Nivå                         | Var                                      | Vad som testas                                                                           |
| ---------------------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------- |
| Enhetstest                   | `tests/CityBike.Tests`                   | Affärsregler isolerat, beroenden mockade med Moq. T1–T6 bygger på `TripServiceTestBase`. |
| Integrationstest (komponent) | `TripServiceIntegrationTests.cs`         | `TripService` med riktig `InMemoryTripRepository`.                                       |
| Integrationstest (API)       | `tests/CityBike.Api.Tests`               | HTTP-anrop mot endpoints via `WebApplicationFactory`.                                    |
| Statisk kodanalys            | `Directory.Build.props`, `.editorconfig` | Fynd i `docs/kodanalys.md`.                                                              |
| Kodtäckning                  | coverlet                                 | Mäts före och efter nya tester.                                                          |

## 4. Testmiljö och verktyg

.NET 10, xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing och coverlet. Körs lokalt enligt README.

## 5. Risker

| Risk                                             | Hur den täcks                          |
| ------------------------------------------------ | -------------------------------------- |
| Fel pris vid gränsvärden (0, 59, 60, 61, 1080 s) | T3                                     |
| Kunden debiteras flera gånger                    | T4                                     |
| Resan sparas fast betalningen misslyckas         | T5 (fynd 1 i `docs/fynd.md`, åtgärdat) |
| Sluttid före starttid                            | T6, mockad `IClock`                    |
| Obehörig åtkomst till kunddata                   | API-test med `X-Api-Key`               |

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

## Resultat

### Antal tester per nivå

| Testnivå                       | Antal | Godkända |
| ------------------------------ | ----: | -------: |
| Enhetstester                   |    56 |       56 |
| Integrationstester (komponent) |     2 |        2 |
| Integrationstester (API)       |     5 |        5 |
| Totalt                         |    63 |       63 |

Samtliga tester är gröna. Inga misslyckade eller hoppade tester.

### Fynd

Totalt antal fynd: 3.
Rättade fynd: 3.

- T5 – Resan sparades trots misslyckad betalning.
- T6 – Sluttid före starttid hanterades inte.
- T3 – Sekundbråk avrundades nedåt.

Samtliga fynd är åtgärdade och verifierade genom tester.
Se `docs/fynd.md`.

### Kodanalys

- Före: 20 varningar.
- Efter: 10 varningar.
- Åtgärdade: 10 varningar.

Kvarvarande varningar är dokumenterade och motiverade
i `docs/kodanalys.md`.

### Kodtäckning

- Line coverage: 91,32 %.
- Branch coverage: 89,06 %.

Mätningen genomfördes den 8 december och gäller CityBike.Core genom CityBike.Tests.
Se `docs/kodtackning.md`.

### Avvikelser från planen

Vi identifierade och rättade felen i TripService genom testning. Inga tester är längre hoppade.

Vi kompletterade även testsviten med två komponent-integrationstester för att verifiera samspelet mellan
TripService, PriceCalculator och InMemoryTripRepository.

Riktig betalningsleverantör, driftsättning, prestanda och fysisk cykelhårdvara ingår inte i testningens omfattning.
