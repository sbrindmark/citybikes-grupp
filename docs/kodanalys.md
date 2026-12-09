# Statisk kodanalys

## Syfte
Att hitta kodkvalitetsproblem automatiskt vid varje bygge, innan koden granskas i en pull request.

## Verktyg och inställningar
- Microsofts inbyggda .NET-analysatorer (CA-regler) och kodstilsregler (IDE-regler).
- `Directory.Build.props` i rotmappen slår på analysen för alla projekt med `AnalysisLevel` satt till `latest-recommended` och `EnforceCodeStyleInBuild` satt till `true`.
- `.editorconfig` höjer CA1031, CA1051, CA2201 och IDE0059 till varningar och stänger av CA1707 för testprojekten.

## Genomförande
Analysen kördes på alla projekt med:

    dotnet build --no-incremental src/CityBike.Core
    dotnet test tests/CityBike.Tests
    dotnet test tests/CityBike.Api.Tests

## Resultat

| Projekt | Före | Efter |
| --- | ---: | ---: |
| CityBike.Core | 15 | 5 |
| CityBike.Tests | 4 | 4 |
| CityBike.Api | 1 | 1 |
| Totalt | 20 | 10 |

Alla tio varningar i `TripLogger` är åtgärdade. De tio som återstår är granskade och motiverade nedan. Samtliga 61 tester är gröna (56 i CityBike.Tests och 5 i CityBike.Api.Tests).

## Åtgärdade fynd i TripLogger

| Regel | Problem | Åtgärd |
| --- | --- | --- |
| CS0219, IDE0059 | Variabeln `unused` tilldelades men användes aldrig | Variabeln togs bort |
| CS8602 | `customerName.Trim()` kraschade om namnet var `null` | `customerName?.Trim() ?? "Okänd kund"` |
| CA1051 | `LastMessage` var ett publikt fält | Gjord till en property med privat set |
| CA1305 | `string.Format` berodde på datorns språkinställning | `CultureInfo.InvariantCulture` anges |
| CA1305 | `int.Parse` berodde på datorns språkinställning | Ersatt med `int.TryParse` och `CultureInfo.InvariantCulture` |
| CA1031 | `catch (Exception)` fångade alla fel | `int.TryParse` används, så inget undantag behöver fångas |
| CA2201 | `throw new Exception(...)` var för allmänt | Ersatt med `InvalidOperationException` |
| CA1822 | `ParseSeconds` och `Fail` använde inga instansdata | Metoderna gjordes `static` |

## Motiverade fynd som inte åtgärdats

| Regel | Fil | Motivering |
| --- | --- | --- |
| CA1822 | `PriceCalculator`, `AgeValidator`, `EmailValidator`, `ReceiptHelper` | Klasserna används som instanser, och `PriceCalculator` injiceras i `TripService` och i API:t via dependency injection. Statiska metoder skulle bryta den designen och alla anrop i koden och testerna. |
| CA1847 | `ReceiptHelper` | Mikrooptimering utan påverkan på funktionen. `ReceiptHelper` ligger utanför den här uppgiften och lämnas oförändrad. |
| CA1051 | `TripServiceTestBase` | Fälten `Trips`, `Payments`, `Clock` och `Service` är `protected` med avsikt, så att testklasserna som ärver basklassen kan styra och verifiera mockarna. Det är testkod och inte en del av systemets publika gränssnitt. |
| CA1861 | `CityBike.Api/Program.cs` | Kundlistan i admin-endpointen är hårdkodad testdata. Endpointen anropas sällan, så att flytta arrayen till ett statiskt fält ger ingen märkbar vinst. |
| CA1707 | Testprojekten | Avstängd i `.editorconfig`. Understreck i testnamn, som `Metod_Scenario_Förväntat`, är xUnits namnkonvention och gör testnamnen läsbara. |

## Beroenden
Projektens NuGet-paket kontrollerades mot kända sårbarheter med:

    dotnet list src/CityBike.Core package --vulnerable
    dotnet list src/CityBike.Api package --vulnerable

Resultat:

    The given project `CityBike.Core` has no vulnerable packages given the current sources.
    The given project `CityBike.Api` has no vulnerable packages given the current sources.

Inga sårbara paket hittades. Kontrollen gjordes mot källan https://api.nuget.org/v3/index.json.

## Slutsats
Kodanalysen hittade tio problem i `TripLogger`, bland annat en möjlig krasch vid `null` och för breda undantag. Alla tio är åtgärdade. De tio varningar som återstår finns i andra delar av koden och är granskade och medvetet lämnade med motivering.