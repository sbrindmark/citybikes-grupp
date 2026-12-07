using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT3Tests : TripServiceTestBase
{
  [Theory]
  [InlineData(0, 10.0)]
  [InlineData(59, 12.5)]
  [InlineData(60, 12.5)]
  [InlineData(61, 15.0)]
  [InlineData(1080, 55.0)]
  public void EndTrip_BoundarySeconds_ChargesExpectedPrice(int seconds, double expectedPrice)
  {
    GivenTrip();
    GivenNow(TimeSpan.FromSeconds(seconds));
    Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

    EndTripResult result = Service.EndTrip(1);

    Assert.Equal(EndTripResult.Completed, result);
    Payments.Verify(p => p.Charge(42, (decimal)expectedPrice), Times.Once());
  }

  [Theory]
  [InlineData(0.5, 12.5)]
  [InlineData(59.5, 12.5)]
  [InlineData(60.5, 15.0)]
  public void EndTrip_FractionalSeconds_RoundsUpToStartedMinute(double seconds, double expectedPrice)
  {
    GivenTrip();
    GivenNow(TimeSpan.FromSeconds(seconds));
    Payments.Setup(p => p.Charge(42, It.IsAny<decimal>())).Returns(true);

    EndTripResult result = Service.EndTrip(1);

    Assert.Equal(EndTripResult.Completed, result);
    Payments.Verify(p => p.Charge(42, (decimal)expectedPrice), Times.Once());
  }
}