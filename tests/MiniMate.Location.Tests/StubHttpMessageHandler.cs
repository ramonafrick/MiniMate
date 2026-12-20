using System.Net;

namespace MiniMate.Location.Tests;

/// <summary>Answers every request with a fixed response; records the requests. Never touches the network.</summary>
public sealed class StubHttpMessageHandler(HttpStatusCode status, string body) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }
}
