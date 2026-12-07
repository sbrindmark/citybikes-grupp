using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceTimeTests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_EndTimeBeforeStart_ReturnsInvalidTrip()
    {
        // Arrange
        var trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(-5));

        // Act
        var result = Service.EndTrip(trip.Id);

        // Assert
        Assert.Equal(EndTripResult.InvalidTrip, result);
        Assert.Null(trip.EndedAtUtc);

        Trips.Verify(
            r => r.Save(It.IsAny<Trip>()),
            Times.Never());

        Payments.Verify(
            p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()),
            Times.Never());
    }
}