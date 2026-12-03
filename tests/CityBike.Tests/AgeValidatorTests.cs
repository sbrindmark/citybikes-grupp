using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorTests
{
    private readonly AgeValidator _validator = new();
    private readonly DateOnly _today = new(2026, 3, 19);

    [Fact]
    public void IsAdult_Turns18Tomorrow_ReturnsFalse()
    {
        var birthDate = new DateOnly(2008, 3, 20);

        bool result = _validator.IsAdult(birthDate, _today);

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18Today_ReturnsTrue()
    {
        var birthDate = new DateOnly(2008, 3, 19);

        bool result = _validator.IsAdult(birthDate, _today);

        Assert.True(result);
    }

    [Fact]
    public void IsAdult_Turned18Yesterday_ReturnsTrue()
    {
        var birthDate = new DateOnly(2008, 3, 18);

        bool result = _validator.IsAdult(birthDate, _today);

        Assert.True(result);
    }
}