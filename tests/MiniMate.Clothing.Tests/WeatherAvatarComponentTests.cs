// Tests for WeatherAvatarComponent — covers: placeholder without data, recommendation rendering with data.
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MiniMate.Modules.Clothing.Application.Contracts;
using MiniMate.Modules.Clothing.Application.Services;
using MiniMate.Modules.Clothing.Resources;
using MiniMate.Modules.Clothing.UI.Components;
using MiniMate.Modules.Weather.Application.Models;
using MiniMate.Modules.Weather.Domain;

namespace MiniMate.Clothing.Tests;

public class WeatherAvatarComponentTests : TestContext
{
    public WeatherAvatarComponentTests()
    {
        Services.AddSingleton<IStringLocalizer<ClothingResources>, FakeLocalizer<ClothingResources>>();
        Services.AddSingleton<IClothingService, ClothingService>();
    }

    [Fact]
    public void Render_WithoutWeatherData_ShowsPlaceholder()
    {
        var cut = RenderComponent<WeatherAvatarComponent>();

        Assert.NotNull(cut.Find(".weather-avatar-placeholder"));
        Assert.Empty(cut.FindAll(".clothing-card"));
    }

    [Fact]
    public void Render_WithWeatherData_ShowsAvatarAndClothingCards()
    {
        var weather = new WeatherData(48.2, 16.4, "Europe/Vienna", "CET", 3600,
            new CurrentWeather("2026-01-01T12:00", 900, 6, 50, 6, 1, 1.5, 1.5, 0, 0, 61, 80, 1010, 5, 180, 8, 1, 8000),
            null);

        var cut = RenderComponent<WeatherAvatarComponent>(p => p.Add(c => c.WeatherData, weather));

        Assert.NotNull(cut.Find("img.avatar-image"));
        Assert.NotEmpty(cut.FindAll(".clothing-card"));
    }
}
