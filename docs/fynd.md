# Fynd

## Fynd 1: Misslyckad betalning sparade ändå resan (TripService)

**Hittat av:** T5 (`TripServiceT4T5Tests.EndTrip_PaymentFails_DoesNotSaveTrip`)

**Beskrivning:** `TripService.EndTrip` satte `EndedAtUtc` och `Price` och anropade `ITripRepository.Save` _innan_ kunden debiterades. Om `IPaymentClient.Charge` returnerade `false` var resan ändå sparad som avslutad och prissatt, trots att ingen betalning genomförts.

**Konsekvens:** Kunden kunde inte avsluta resan igen (resultatet blev `AlreadyEnded`), så en ny betalning gick aldrig att genomföra och företaget gick miste om intäkten.

**Åtgärd:** Ordningen byttes så att kunden debiteras först. Resan uppdateras och sparas bara om betalningen lyckas. Vid misslyckad betalning returneras `PaymentFailed` och resan lämnas orörd.

**Verifiering:** T5 var rött före åtgärden och är grönt efter. T4 (betalning dras exakt en gång) är fortsatt grönt.

## Fynd 2: Sluttid före starttid hanterades inte (TripService)

**Hittat av:** T6 (`TripServiceTimeTests.EndTrip_EndTimeBeforeStart_ReturnsInvalidTrip`)

**Beskrivning:** `TripService.EndTrip` kontrollerade inte om sluttiden var före starttiden. Det ledde till att `PriceCalculator` fick ett negativt antal sekunder och kastade ett `ArgumentOutOfRangeException`.

**Konsekvens:** Systemet kunde inte hantera en resa med ogiltiga tidsuppgifter på ett kontrollerat sätt.

**Åtgärd:** En kontroll (Guard Clause) lades till i `TripService` som returnerar `InvalidTrip` om sluttiden är före starttiden. Resan lämnas orörd och kunden debiteras inte.

**Verifiering:** T6 var rött före åtgärden och är grönt efter. Testet verifierar även att resan inte avslutas eller sparas och att kunden inte debiteras.

## Fynd 3: Sekundbråk avrundades nedåt (TripService)

**Hittat av:** T3 (`TripServiceT3Tests.EndTrip_FractionalSeconds_RoundsUpToStartedMinute`)

**Beskrivning:** `TripService.EndTrip` räknade ut resans längd med `(int)(now - trip.StartedAtUtc).TotalSeconds`. Omvandlingen till heltal kapade bort sekundbråket, så en resa på 0,5 sekunder räknades som 0 sekunder och en resa på 60,5 sekunder som 60 sekunder.

**Konsekvens:** Kunden debiterades för en minut för lite när resan gick in i en ny minut med mindre än en hel sekund. En resa på 0,5 sekunder kostade 10 kr i stället för 12,50 kr, och en resa på 60,5 sekunder kostade 12,50 kr i stället för 15 kr. Det strider mot P2, där varje påbörjad minut ska räknas.

**Åtgärd:** Resans längd avrundas nu uppåt till hela sekunder med `Math.Ceiling` innan den skickas till `PriceCalculator`.

**Verifiering:** T3-testerna för 0,5 och 60,5 sekunder var röda före åtgärden och är gröna efter. Testerna för hela sekunder (0, 59, 60, 61 och 1080) är fortsatt gröna, och hela testsviten går igenom (56 tester).
