using System;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;

namespace GrammarNazi.Tests;

public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _responseContent;
    private readonly int _latency; // Simulate network latency

    public MockHttpMessageHandler(HttpStatusCode statusCode, string response, int latency = 50)
    {
        _statusCode = statusCode;
        _responseContent = response;

        _latency = latency;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Simulate network latency
        await Task.Delay(_latency, cancellationToken);

        return new HttpResponseMessage
        {
            StatusCode = _statusCode,
            Content = new StringContent(_responseContent)
        };
    }
}
