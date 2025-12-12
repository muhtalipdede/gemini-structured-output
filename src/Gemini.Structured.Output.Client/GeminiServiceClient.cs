using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Gemini.Structured.Output.Core.Models;

namespace Gemini.Structured.Output.Client;

public class GeminiServiceClient : IGeminiServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string BaseUrlTemplate = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

    public GeminiServiceClient(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
    }

    public async Task<ContentGenerationResponse> GenerateContentAsync(string prompt, ResponseSchema responseSchema, string model = "gemini-2.5-flash", CancellationToken cancellationToken = default)
    {
        var requestBody = CreateRequestBody(prompt, responseSchema);
        var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
        var url = string.Format(BaseUrlTemplate, model);

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };

        request.Headers.Add("x-goog-api-key", _apiKey);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadFromJsonAsync<ContentGenerationResponse>(cancellationToken: cancellationToken);

        if (responseContent == null)
        {
            throw new InvalidOperationException("Failed to deserialize response content.");
        }

        return responseContent;
    }

    private static string CreateRequestBody(string prompt, ResponseSchema responseSchema)
    {
        var requestObject = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                responseJsonSchema = responseSchema.ToJsonElement()
            }
        };

        return JsonSerializer.Serialize(requestObject, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }
}