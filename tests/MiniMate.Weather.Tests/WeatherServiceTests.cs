// Tests for WeatherService.GetCurrentWeatherAsync — covers: JSON mapping, invariant-culture URL, failure returns null.
using System.Net;
using MiniMate.Modules.Weather.Application.Services;
using MiniMate.Modules.Weather.Resources;

namespace MiniMate.Weather.Tests;

public class WeatherServiceTests
{
    private const string CurrentJson = """
        {"latitude":48.2,"longitude":16.37,"utc_offset_seconds":3600,"timezone":"Europe/Vienna","timezone_abbreviation":"CET",
         "current":{"time":"2026-01-01T12:00","interval":900,"temperature_2m":4.5,"relative_humidity_2m":80,"apparent_temperature":1.0,
         "is_day":1,"precipitation":0,"rain":0,"showers":0,"snowfall":0,"weather_code":3,"cloud_cover":100,"surface_pressure":1010,
         "wind_speed_10m":12,"wind_direction_10m":90,"wind_gusts_10m":20,"uv_index":1,"visibility":10000}}
        """;

    private static (WeatherService Sut, StubHttpMessageHandler Handler) Create(HttpStatusCode status, string body)
    {
        var handler = new StubHttpMessageHandler(status, body);
        return (new WeatherService(new HttpClient(handler), new FakeLocalizer<WeatherResources>()), handler);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_ValidResponse_MapsTemperature()
    {
        var (sut, _) = Create(HttpStatusCode.OK, CurrentJson);

        var result = await sut.GetCurrentWeatherAsync(48.2, 16.37);

        Assert.NotNull(result);
        Assert.Equal(4.5, result.Current.Temperature);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_GermanCulture_StillSendsDotDecimalCoordinates()
    {
        var (sut, handler) = Create(HttpStatusCode.OK, CurrentJson);
        var previous = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-AT");
        try
        {
            await sut.GetCurrentWeatherAsync(48.2, 16.37);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previous;
        }

        Assert.Contains("latitude=48.2000", handler.Requests.Single().RequestUri!.Query);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_ServerError_ReturnsNull()
    {
        var (sut, _) = Create(HttpStatusCode.ServiceUnavailable, "");

        Assert.Null(await sut.GetCurrentWeatherAsync(48.2, 16.37));
    }
}
