// Tests for WeatherData — covers: hemisphere, wind direction normalisation, unit fallbacks.
using MiniMate.Modules.Weather.Application.Models;
using MiniMate.Modules.Weather.Domain;
using MiniMate.Modules.Weather.Resources;

namespace MiniMate.Weather.Tests;

public class WeatherDataTests
{
    private static WeatherData Create(double lat = 48.2, int windDirection = 0, double temp = 4.5)
        => new(lat, 16.4, "Europe/Vienna", "CET", 3600,
            new CurrentWeather("2026-01-01T12:00", 900, temp, 50, temp, 1, 0, 0, 0, 0, 0, 10, 1013, 5, windDirection, 8, 3, 10000),
            null);

    [Theory]
    [InlineData(48.2, true)]
    [InlineData(0, true)]
    [InlineData(-33.9, false)]
    public void IsNorthernHemisphere_DependsOnLatitude(double lat, bool expected)
        => Assert.Equal(expected, Create(lat).IsNorthernHemisphere);

    [Theory]
    [InlineData(0)]
    [InlineData(359)]
    [InlineData(360)]
    [InlineData(-1)]
    public void WindDirection_NorthIncludingWrapAround_ReturnsNorth(int degrees)
        => Assert.Equal(WeatherResources.Wind_N, Create(windDirection: degrees).WindDirection);

    [Fact]
    public void Temperature_WithoutUnits_FallsBackToCelsius()
        => Assert.EndsWith("°C", Create().Temperature);
}
