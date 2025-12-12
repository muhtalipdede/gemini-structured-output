using Gemini.Structured.Output.Application.Interfaces;
using Gemini.Structured.Output.Application.Services;
using Gemini.Structured.Output.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Gemini.Structured.Output.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, string geminiApiKey)
    {
        // Add Gemini Client
        services.AddGeminiClient(geminiApiKey);
        
        // Add Application Services
        services.AddScoped<IContentGenerationService, ContentGenerationService>();
        
        return services;
    }
}