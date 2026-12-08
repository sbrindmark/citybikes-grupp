# Kodtäckning

## Syfte

Syftet var att undersöka hur kodtäckningen förändrades efter att T6 och två integrationstester för TripService lades till.

## Verktyg

- xUnit – automatiserade tester.
- Moq – mockning av beroenden.
- Coverlet – mätning av kodtäckning.

## Genomförande

Kodtäckningen mättes före och efter ändringarna med följande kommando:

```bash
dotnet test tests/CityBike.Tests --collect:"XPlat Code Coverage"
```

## Resultat före och efter mina ändringar

| Mätning            |    Före |   Efter |
| ------------------ | ------: | ------: |
| Antal tester       |      45 |      48 |
| Godkända tester    |      45 |      48 |
| Misslyckade tester |       0 |       0 |
| Line coverage      | 82,85 % | 88,76 % |
| Branch coverage    | 96,42 % | 98,27 % |

## Tillagda tester

- T6 – sluttid före starttid.
- Integrationstest – lyckad betalning.
- Integrationstest – misslyckad betalning.

## Aktuell kodtäckning – 2026-12-08

Efter att gruppens övriga ändringar och tester integrerats genomfördes en ny mätning med samma kommando.

| Mätning            | 7 december | 8 december |
| ------------------ | ---------: | ---------: |
| Antal tester       |         56 |         58 |
| Godkända tester    |         56 |         58 |
| Misslyckade tester |          0 |          0 |
| Line coverage      |    91,32 % |    91,32 % |
| Branch coverage    |    89,06 % |    89,06 % |

Mätningen gäller CityBike.Core genom testprojektet CityBike.Tests. API-integrationstesterna ingår inte i denna mätning.

## Slutsats

Efter mina ändringar ökade Line coverage med 5,91 procentenheter och Branch coverage med 1,85 procentenheter.

De nya testerna täcker hantering av ogiltig sluttid samt samspelet mellan TripService, PriceCalculator och InMemoryTripRepository vid lyckad och misslyckad betalning.

Efter gruppens fortsatta utveckling finns nu 58 Core-tester och samtliga går igenom.

Trots att antalet tester ökade från 56 till 58 mellan de två senaste mätningarna är kodtäckningen oförändrad. Det visar att fler tester inte automatiskt innebär högre kodtäckning, utan även kan förstärka verifieringen av kod som redan täcks.

En hög kodtäckning är positiv, men innebär inte automatiskt att systemet är helt felfritt.
