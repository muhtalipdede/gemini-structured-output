using Microsoft.Extensions.DependencyInjection;

namespace Gemini.Structured.Output.Client;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGeminiClient(this IServiceCollection services, string apiKey)
    {
        services.AddHttpClient<IGeminiServiceClient, GeminiServiceClient>((serviceProvider, client) =>
        {
            // HttpClient configuration if needed
        });
        
        services.AddSingleton<IGeminiServiceClient>(serviceProvider =>
        {
            var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient();
            return new GeminiServiceClient(httpClient, apiKey);
        });

        return services;
    }
}