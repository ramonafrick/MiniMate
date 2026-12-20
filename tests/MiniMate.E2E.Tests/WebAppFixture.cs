using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Microsoft.Playwright;

namespace MiniMate.E2E.Tests;

/// <summary>
/// One browser and one running web host for all E2E tests.
/// Set MINIMATE_BASE_URL to test an already running or published host; otherwise the fixture
/// starts MiniMate.Web with `dotnet run` on a free port and stops it afterwards.
/// </summary>
public sealed class WebAppFixture : IAsyncLifetime
{
    private Process? _host;
    private IPlaywright? _playwright;

    public string BaseUrl { get; private set; } = "";
    public IBrowser Browser { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        BaseUrl = Environment.GetEnvironmentVariable("MINIMATE_BASE_URL")?.TrimEnd('/') ?? await StartHostAsync();
        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    public async Task DisposeAsync()
    {
        if (Browser is not null) await Browser.CloseAsync();
        _playwright?.Dispose();
        if (_host is { HasExited: false })
        {
            _host.Kill(entireProcessTree: true);
            await _host.WaitForExitAsync();
        }
    }

    /// <summary>New context per test: German locale, Vienna geolocation granted, German UI.</summary>
    public Task<IBrowserContext> NewContextAsync(bool grantGeolocation = true) => Browser.NewContextAsync(new()
    {
        Locale = "de-AT",
        ViewportSize = new() { Width = 390, Height = 844 },
        Geolocation = new() { Latitude = 48.2082f, Longitude = 16.3738f },
        Permissions = grantGeolocation ? ["geolocation"] : [],
    });

    private async Task<string> StartHostAsync()
    {
        var port = GetFreePort();
        var url = $"http://localhost:{port}";
        var root = FindRepoRoot();

        _host = Process.Start(new ProcessStartInfo("dotnet", $"run --project src/MiniMate.Web --urls {url} --launch-profile http")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            Environment = { ["ASPNETCORE_ENVIRONMENT"] = "Development" },
        })!;
        // Drain output so the process never blocks on a full pipe.
        _host.OutputDataReceived += (_, _) => { };
        _host.ErrorDataReceived += (_, _) => { };
        _host.BeginOutputReadLine();
        _host.BeginErrorReadLine();

        using var http = new HttpClient();
        var deadline = DateTime.UtcNow.AddMinutes(3);
        while (DateTime.UtcNow < deadline)
        {
            if (_host.HasExited) throw new InvalidOperationException("MiniMate.Web exited before it became reachable.");
            try
            {
                if ((await http.GetAsync(url)).IsSuccessStatusCode) return url;
            }
            catch (HttpRequestException) { }
            await Task.Delay(500);
        }
        throw new TimeoutException($"MiniMate.Web did not answer on {url} within 3 minutes.");
    }

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "src", "MiniMate.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Repository root (src/MiniMate.sln) not found.");
    }
}

[CollectionDefinition("Web")]
public class WebCollection : ICollectionFixture<WebAppFixture>;
