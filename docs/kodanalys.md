# Statisk kodanalys

Syftet är att hitta kodkvalitetsproblem automatiskt vid varje bygge, innan koden granskas i en pull request.

**Verktyg:** Microsofts inbyggda .NET-analysatorer (CA-regler) och kodstilsregler (IDE-regler).

**Inställningar:**
- `Directory.Build.props` slår på analysen för alla projekt med `AnalysisLevel` = `latest-recommended` och `EnforceCodeStyleInBuild` = `true`.
- `.editorconfig` höjer CA1031, CA1051, CA2201 och IDE0059 till varningar.

**Körning:** `dotnet build --no-incremental <projekt>` för `src/CityBike.Core`, `src/CityBike.Api`, `tests/CityBike.Tests` och `tests/CityBike.Api.Tests`.

## Före

Fullständig utskrift: [`analys-fore.txt`](analys-fore.txt) (analysen påslagen, `TripLogger` ännu inte rättad).

| Projekt | Varningar |
| --- | ---: |
| CityBike.Core | 15 |
| CityBike.Api | 1 |
| CityBike.Tests | 4 |
| CityBike.Api.Tests | 0 |
| **Totalt** | **20** |

## Åtgärdade

Alla tio varningar i `TripLogger` är åtgärdade.

| Regel | Problem | Åtgärd |
| --- | --- | --- |
| CS0219, IDE0059 | Variabeln `unused` tilldelades men användes aldrig | Variabeln togs bort |
| CS8602 | `customerName.Trim()` kraschade om namnet var `null` | `customerName?.Trim() ?? "Okänd kund"` |
| CA1051 | `LastMessage` var ett publikt fält | Gjord till en property med privat set |
| CA1305 | `string.Format` berodde på datorns språkinställning | `CultureInfo.InvariantCulture` anges |
| CA1305 | `int.Parse` berodde på datorns språkinställning | Ersatt med `int.TryParse` och `CultureInfo.InvariantCulture` |
| CA1031 | `catch (Exception)` fångade alla fel | `int.TryParse` används, så inget undantag behöver fångas |
| CA2201 | `throw new Exception(...)` var för allmänt | Ersatt med `InvalidOperationException` |
| CA1822 (2 st) | `ParseSeconds` och `Fail` använde inga instansdata | Metoderna gjordes `static` |

## Undertryckta

| Regel | Var | Hur | Motivering |
| --- | --- | --- | --- |
| CA1707 | Testprojekten (`tests/**.cs`) | `.editorconfig`: `severity = none` | Understreck i testnamn (`Metod_Situation_Förväntat`) är xUnits namnkonvention och gör testnamnen läsbara. |

Inga varningar är undertryckta i koden med `#pragma` eller `[SuppressMessage]`.

## Efter

Fullständig utskrift: [`analys-efter.txt`](analys-efter.txt) (nuvarande `main`).

| Projekt | Varningar |
| --- | ---: |
| CityBike.Core | 5 |
| CityBike.Api | 1 |
| CityBike.Tests | 4 |
| CityBike.Api.Tests | 0 |
| **Totalt** | **10** |

De tio kvarvarande varningarna är granskade och medvetet lämnade:

| Regel | Fil | Motivering |
| --- | --- | --- |
| CA1822 (4 st) | `PriceCalculator`, `AgeValidator`, `EmailValidator`, `ReceiptHelper` | Klasserna används som instanser, och `PriceCalculator` injiceras i `TripService` och i API:t via dependency injection. Statiska metoder skulle bryta den designen och alla anrop i koden och testerna. |
| CA1847 | `ReceiptHelper` | Mikrooptimering utan påverkan på funktionen. `ReceiptHelper` ligger utanför uppgiften och lämnas oförändrad. |
| CA1861 | `CityBike.Api/Program.cs` | Kundlistan i admin-endpointen är hårdkodad testdata. Att flytta arrayen till ett statiskt fält ger ingen märkbar vinst. |
| CA1051 (4 st) | `TripServiceTestBase` | Fälten `Trips`, `Payments`, `Clock` och `Service` är `protected` med avsikt, så att testklasserna som ärver kan styra och verifiera mockarna. Det är testkod och inte en del av systemets publika gränssnitt. |

## Beroenden

Kända sårbarheter i NuGet-paketen kontrollerades för backend-projekten:

```
> dotnet list src/CityBike.Core package --vulnerable
The given project `CityBike.Core` has no vulnerable packages given the current sources.

> dotnet list src/CityBike.Api package --vulnerable
The given project `CityBike.Api` has no vulnerable packages given the current sources.
```

Även testprojekten och transitiva paket kontrollerades med `--include-transitive` (resultat sist i [`analys-efter.txt`](analys-efter.txt)). **Inga kända sårbarheter** i något projekt.

| Paket | Version | Används i |
| --- | --- | --- |
| xunit | 2.9.3 | CityBike.Tests, CityBike.Api.Tests |
| xunit.runner.visualstudio | 3.1.4 | CityBike.Tests, CityBike.Api.Tests |
| Microsoft.NET.Test.Sdk | 17.14.1 | CityBike.Tests, CityBike.Api.Tests |
| coverlet.collector | 6.0.4 | CityBike.Tests, CityBike.Api.Tests |
| Moq | 4.21.0 | CityBike.Tests |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.0 | CityBike.Api.Tests |

`CityBike.Core` och `CityBike.Api` har inga externa NuGet-paket utöver .NET 10.
