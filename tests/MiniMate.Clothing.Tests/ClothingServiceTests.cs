// Tests for ClothingService — covers: temperature bands, rain/snow/wind rules, localized output is never empty.
using MiniMate.Modules.Clothing.Application.Services;
using MiniMate.Modules.Clothing.Domain;
using MiniMate.Modules.Clothing.Resources;
using MiniMate.Modules.Weather.Application.Models;
using MiniMate.Modules.Weather.Domain;

namespace MiniMate.Clothing.Tests;

public class ClothingServiceTests
{
    private readonly ClothingService _sut = new(new FakeLocalizer<ClothingResources>());

    private static WeatherData Weather(double temp, double rain = 0, double snow = 0, double wind = 5, int code = 0, double? apparent = null)
        => new(48.2, 16.4, "Europe/Vienna", "CET", 3600,
            new CurrentWeather("2026-01-01T12:00", 900, temp, 50, apparent ?? temp, 1, rain, rain, 0, snow, code, 10, 1013, wind, 180, wind, 3, 10000),
            null);

    [Fact]
    public void GetClothingRecommendation_VeryColdWithSnow_ReturnsExtremeColdDescription()
    {
        var result = _sut.GetClothingRecommendation(Weather(-15, snow: 2));

        Assert.Equal(WeatherDescription.ExtremeColdWithSnow, result.WeatherDescription);
    }

    [Fact]
    public void GetClothingRecommendation_CoolWithRain_RecommendsUmbrella()
    {
        var result = _sut.GetClothingRecommendation(Weather(6, rain: 1.5));

        Assert.Equal(WeatherDescription.CoolWithRain, result.WeatherDescription);
        Assert.Contains(nameof(ClothingItem.Umbrella), string.Join(',', result.ClothingItems), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void GetClothingRecommendation_CoolAndWindy_ReturnsWindbreakerRecommendation()
    {
        var result = _sut.GetClothingRecommendation(Weather(5, wind: 40));

        Assert.Equal(WeatherDescription.CoolAndWindy, result.WeatherDescription);
    }

    [Theory]
    [InlineData(-20)]
    [InlineData(0)]
    [InlineData(9.9)]
    [InlineData(15)]
    [InlineData(22)]
    [InlineData(30)]
    [InlineData(38)]
    public void GetClothingRecommendation_AnyTemperature_ReturnsCompleteRecommendation(double temp)
    {
        var result = _sut.GetClothingRecommendation(Weather(temp));

        Assert.False(string.IsNullOrWhiteSpace(result.Description));
        Assert.NotEmpty(result.ClothingItems);
    }
}
