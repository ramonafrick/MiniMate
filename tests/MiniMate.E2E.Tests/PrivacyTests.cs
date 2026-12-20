// E2E privacy tests — covers: the app only talks to its own host and the two documented weather/geocoding APIs.
using Microsoft.Playwright;

namespace MiniMate.E2E.Tests;

[Collection("Web")]
[Trait("Category", "E2E")]
public class PrivacyTests(WebAppFixture app)
{
    private static readonly string[] AllowedExternalHosts =
        ["api.open-meteo.com", "geocoding-api.open-meteo.com", "nominatim.openstreetmap.org"];

    [Theory]
    [InlineData("/")]
    [InlineData("/wheater-today")]
    [InlineData("/profile")]
    public async Task Page_OnlyRequestsOwnHostAndDocumentedApis(string path)
    {
        await using var context = await app.NewContextAsync();
        await ExternalApiStubs.InstallAsync(context);
        var page = await context.NewPageAsync();
        var hosts = new HashSet<string>();
        page.Request += (_, r) => hosts.Add(new Uri(r.Url).Host);

        await page.GotoAsync(app.BaseUrl + path);
        await page.Locator("nav .nav-link").First.WaitForAsync(new() { Timeout = 60_000 });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var own = new Uri(app.BaseUrl).Host;
        var unexpected = hosts.Where(h => h != own && !AllowedExternalHosts.Contains(h)).ToList();
        Assert.Empty(unexpected);
    }

    [Fact]
    public async Task NavigationIcons_UseTheSelfHostedFont()
    {
        await using var context = await app.NewContextAsync();
        await ExternalApiStubs.InstallAsync(context);
        var page = await context.NewPageAsync();

        await page.GotoAsync(app.BaseUrl + "/");
        await page.Locator("nav .material-symbols-outlined").First.WaitForAsync(new() { Timeout = 60_000 });

        var loaded = await page.EvaluateAsync<bool>("document.fonts.check(\"24px 'Material Symbols Outlined'\")");
        Assert.True(loaded);
    }
}
