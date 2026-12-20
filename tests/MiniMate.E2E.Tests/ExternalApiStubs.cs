using Microsoft.Playwright;

namespace MiniMate.E2E.Tests;

/// <summary>Replaces every external API call with a fixed answer so E2E tests are deterministic and offline.</summary>
public static class ExternalApiStubs
{
    private const string ForecastJson = """
        {"latitude":48.2,"longitude":16.37,"utc_offset_seconds":3600,"timezone":"Europe/Vienna","timezone_abbreviation":"CET",
         "current_units":{"temperature_2m":"°C","apparent_temperature":"°C"},
         "current":{"time":"2026-01-01T12:00","interval":900,"temperature_2m":4.5,"relative_humidity_2m":80,"apparent_temperature":3.0,
         "is_day":1,"precipitation":0,"rain":0,"showers":0,"snowfall":0,"weather_code":3,"cloud_cover":100,"surface_pressure":1010,
         "wind_speed_10m":12,"wind_direction_10m":90,"wind_gusts_10m":20,"uv_index":1,"visibility":10000},
         "hourly":{"time":[],"temperature_2m":[],"precipitation_probability":[],"precipitation":[],"rain":[],"showers":[],"weather_code":[],"cloud_cover":[],"wind_speed_10m":[]},
         "daily":{"time":[],"weather_code":[],"temperature_2m_max":[],"temperature_2m_min":[],"precipitation_sum":[],"precipitation_probability_max":[],"wind_speed_10m_max":[]}}
        """;

    private const string NominatimJson = """{"address":{"city":"Wien","country":"Österreich"}}""";

    public static async Task InstallAsync(IBrowserContext context)
    {
        await context.RouteAsync("**/api.open-meteo.com/**", r => r.FulfillAsync(new() { ContentType = "application/json", Body = ForecastJson }));
        await context.RouteAsync("**/geocoding-api.open-meteo.com/**", r => r.FulfillAsync(new() { ContentType = "application/json", Body = """{"results":[]}""" }));
        await context.RouteAsync("**/nominatim.openstreetmap.org/**", r => r.FulfillAsync(new() { ContentType = "application/json", Body = NominatimJson }));
    }
}
