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
