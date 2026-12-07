using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT1T2Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_ReturnsAlreadyEndedAndDoesNotCharge()
    {
        GivenTrip().EndedAtUtc = Start;

        EndTripResult result = Service.EndTrip(1);

        Assert.Equal(EndTripResult.AlreadyEnded, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }
}
