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

## Resultat

| Mätning            |    Före |   Efter |
| ------------------ | ------: | ------: |
| Antal tester       |      45 |      48 |
| Godkända tester    |      45 |      48 |
| Misslyckade tester |       0 |       0 |
| Line coverage      | 82,85 % | 88,76 % |
| Branch coverage    | 96,42 % | 98,27 % |

Uppdatering 7 december: på nuvarande main (56 tester, alla gröna) är line coverage 91,3 % och branch coverage 89,1 %, mätt med samma kommando.

## Tillagda tester

- T6 – sluttid före starttid.
- Integrationstest – lyckad betalning.
- Integrationstest – misslyckad betalning.

## Slutsats

Efter ändringarna ökade Line coverage med 5,91 procentenheter och Branch coverage med 1,85 procentenheter.

De nya testerna täcker hantering av ogiltig sluttid samt samspelet mellan TripService, PriceCalculator och InMemoryTripRepository vid lyckad och misslyckad betalning.

Samtliga 48 tester gick igenom efter ändringarna. En högre kodtäckning är positiv, men innebär inte automatiskt att systemet är helt felfritt.
