using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT4T5Tests : TripServiceTestBase
{
    // T4: betalningen dras exakt en gång

    [Fact]
    public void EndTrip_CompletedTrip_ChargesCustomerExactlyOnceWithCalculatedPrice()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(10));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, result);
        Payments.Verify(p => p.Charge(42, 35m), Times.Once);
        Payments.VerifyNoOtherCalls();
    }

    [Fact]
    public void EndTrip_CalledTwiceOnSameTrip_ChargesOnlyOnce()
    {
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(10));
        Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

        EndTripResult first = Service.EndTrip(1);
        EndTripResult second = Service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, first);
        Assert.Equal(EndTripResult.AlreadyEnded, second);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Once);
    }

    [Fact]
    public void EndTrip_TripNotFound_DoesNotCharge()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    }
}
