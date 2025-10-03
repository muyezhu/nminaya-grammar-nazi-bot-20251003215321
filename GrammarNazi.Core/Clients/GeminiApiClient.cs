using GrammarNazi.Domain.Clients;
using GrammarNazi.Domain.Entities.GeminiAPI;
using GrammarNazi.Domain.Entities.Settings;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace GrammarNazi.Core.Clients;

public class GeminiApiClient(IHttpClientFactory httpClientFactory, IOptions<GeminiApiSettings> options) : IGeminiApiClient
{
    private readonly string _apiKey = options.Value.ApiKey;

    public async Task<GenerateContentResponse> GenerateContent(string promt)
    {
        var httpClient = httpClientFactory.CreateClient("geminiApi");

        var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}")
        {
            Content = JsonContent.Create(GenerateContentRequest.CreateRequestObject(promt))
        };

        var response = await httpClient.SendAsync(request);

        if (response.StatusCode != HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            
            // Throw HttpRequestException for service availability issues to enable proper retry/warning handling
            if (response.StatusCode == HttpStatusCode.ServiceUnavailable 
                || response.StatusCode == HttpStatusCode.TooManyRequests
                || response.StatusCode == HttpStatusCode.GatewayTimeout
                || response.StatusCode == HttpStatusCode.BadGateway)
            {
                throw new HttpRequestException($"Gemini API temporary issue: {response.StatusCode}", 
                    new Exception(responseContent), 
                    response.StatusCode);
            }
            
            throw new InvalidOperationException($"Unsuccessful Gemini API response {response.StatusCode}", 
                new Exception(responseContent));
        }

        var content = await response.Content.ReadAsStringAsync();

        return JsonConvert.DeserializeObject<GenerateContentResponse>(content);
    }
}
