using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceIntegrationTests
{
    [Fact]
    public void EndTrip_SuccessfulPayment_SavesCompletedTrip()
    {
        // Arrange
        var repository = new InMemoryTripRepository();
        var priceCalculator = new PriceCalculator();

        var payments = new Mock<IPaymentClient>();
        var clock = new Mock<IClock>();

        var start = new DateTime(
            2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

        var end = start.AddMinutes(5);

        var trip = new Trip
        {
            Id = 1,
            BikeId = 7,
            CustomerId = 42,
            StartedAtUtc = start
        };

        repository.Add(trip);

        clock.Setup(c => c.UtcNow).Returns(end);

        payments.Setup(p => p.Charge(42, 22.50m))
            .Returns(true);

        var service = new TripService(
            repository,
            payments.Object,
            clock.Object,
            priceCalculator);

        // Act
        var result = service.EndTrip(trip.Id);

        // Assert
        var savedTrip = repository.GetById(trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
        Assert.NotNull(savedTrip);
        Assert.Equal(end, savedTrip.EndedAtUtc);
        Assert.Equal(22.50m, savedTrip.Price);

        payments.Verify(
            p => p.Charge(42, 22.50m),
            Times.Once());
    }



    // Integration test för att verifiera att om betalningen misslyckas så ska trippen inte uppdateras med end time och price.
    [Fact]
    public void EndTrip_FailedPayment_LeavesTripUnchanged()
    {
        // Arrange
        var repository = new InMemoryTripRepository();
        var priceCalculator = new PriceCalculator();

        var payments = new Mock<IPaymentClient>();
        var clock = new Mock<IClock>();

        var start = new DateTime(
            2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

        var trip = new Trip
        {
            Id = 1,
            BikeId = 7,
            CustomerId = 42,
            StartedAtUtc = start
        };

        repository.Add(trip);

        clock.Setup(c => c.UtcNow)
            .Returns(start.AddMinutes(5));

        payments.Setup(p => p.Charge(42, 22.50m))
            .Returns(false);

        var service = new TripService(
            repository,
            payments.Object,
            clock.Object,
            priceCalculator);

        // Act
        var result = service.EndTrip(trip.Id);

        // Assert
        var savedTrip = repository.GetById(trip.Id);

        Assert.Equal(EndTripResult.PaymentFailed, result);
        Assert.NotNull(savedTrip);
        Assert.Null(savedTrip.EndedAtUtc);
        Assert.Null(savedTrip.Price);

        payments.Verify(
            p => p.Charge(42, 22.50m),
            Times.Once());
    }
}