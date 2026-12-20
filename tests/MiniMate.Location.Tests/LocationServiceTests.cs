// Tests for LocationService.SearchLocationAsync — covers: short query guard, success mapping, HTTP failure.
using System.Net;
using MiniMate.Modules.Location.Application.Services;

namespace MiniMate.Location.Tests;

public class LocationServiceTests
{
    private static (LocationService Sut, StubHttpMessageHandler Handler) Create(HttpStatusCode status, string body)
    {
        var handler = new StubHttpMessageHandler(status, body);
        return (new LocationService(new HttpClient(handler)), handler);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a")]
    public async Task SearchLocationAsync_QueryTooShort_ReturnsEmptyWithoutRequest(string query)
    {
        var (sut, handler) = Create(HttpStatusCode.OK, "{}");

        var result = await sut.SearchLocationAsync(query);

        Assert.Empty(result);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task SearchLocationAsync_ValidResponse_ReturnsLocations()
    {
        const string json = """{"results":[{"id":1,"name":"Wien","latitude":48.2,"longitude":16.37,"country":"Österreich"}]}""";
        var (sut, handler) = Create(HttpStatusCode.OK, json);

        var result = await sut.SearchLocationAsync("Wien");

        var location = Assert.Single(result);
        Assert.Equal("Wien", location.Name);
        Assert.Contains("name=Wien", handler.Requests.Single().RequestUri!.Query);
    }

    [Fact]
    public async Task SearchLocationAsync_ServerError_ReturnsEmpty()
    {
        var (sut, _) = Create(HttpStatusCode.InternalServerError, "");

        var result = await sut.SearchLocationAsync("Wien");

        Assert.Empty(result);
    }
}
