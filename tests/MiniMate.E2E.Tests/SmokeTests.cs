// E2E smoke tests — covers: every page loads without console/page errors, weather flow with stubbed APIs.
using Microsoft.Playwright;

namespace MiniMate.E2E.Tests;

[Collection("Web")]
[Trait("Category", "E2E")]
public class SmokeTests(WebAppFixture app)
{
    [Theory]
    [InlineData("/")]
    [InlineData("/wheater-today")]
    [InlineData("/calendar")]
    [InlineData("/profile")]
    public async Task Page_Loads_WithoutPageErrors(string path)
    {
        await using var context = await app.NewContextAsync();
        await ExternalApiStubs.InstallAsync(context);
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, e) => errors.Add(e);
        page.Console += (_, m) => { if (m.Type == "error") errors.Add(m.Text); };

        await page.GotoAsync(app.BaseUrl + path);
        await page.Locator("nav .nav-link").First.WaitForAsync(new() { Timeout = 60_000 });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Weather_WithGrantedLocation_ShowsStubbedTemperature()
    {
        await using var context = await app.NewContextAsync();
        await ExternalApiStubs.InstallAsync(context);
        var page = await context.NewPageAsync();

        await page.GotoAsync(app.BaseUrl + "/wheater-today");
        await page.GetByRole(AriaRole.Button, new() { Name = "Mein Standort" }).ClickAsync();

        await Assertions.Expect(page.Locator(".current-temp")).ToContainTextAsync("4,5", new() { Timeout = 30_000 });
    }
}
