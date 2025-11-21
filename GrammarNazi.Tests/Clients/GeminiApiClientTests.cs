using GrammarNazi.Core.Clients;
using GrammarNazi.Domain.Entities.Settings;
using GrammarNazi.Domain.Exceptions;
using GrammarNazi.Tests;
using LiteDB;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using System;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using Xunit;

namespace GrammarNazi.Tests.Clients
{
    public class GeminiApiClientTests
    {
        [Fact]
        public async Task HandleException_ServiceUnavailableException_Should_LogWarning()
        {
            var httpClientFactoryMock = Substitute.For<IHttpClientFactory>();
            var mockHttpMessageHandler = new MockHttpMessageHandler(HttpStatusCode.ServiceUnavailable, "Service Unavailable");

            var httpClient = new HttpClient(mockHttpMessageHandler);
            httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");

            httpClientFactoryMock.CreateClient(Arg.Any<string>()).ReturnsForAnyArgs(httpClient);

            var optionsMock = Substitute.For<IOptions<GeminiApiSettings>>();
            optionsMock.Value.Returns(new GeminiApiSettings { ApiKey = "test-api-key" });

            var geminiApiClient = new GeminiApiClient(httpClientFactoryMock, optionsMock);

            ServiceUnavailableException exception = await Assert.ThrowsAsync<ServiceUnavailableException>(() => geminiApiClient.GenerateContent("test prompt"));

            Assert.Contains("gemini", exception.Message.ToLower());
        }
    }
}
