using Gemini.Structured.Output.Application.Interfaces;
using Gemini.Structured.Output.Client;
using Gemini.Structured.Output.Core.Models;
using Microsoft.Extensions.Logging;

namespace Gemini.Structured.Output.Application.Services;

public class ContentGenerationService : IContentGenerationService
{
    private readonly IGeminiServiceClient _geminiClient;
    private readonly ILogger<ContentGenerationService> _logger;
    private const string DefaultModel = "gemini-2.5-flash";

    public ContentGenerationService(IGeminiServiceClient geminiClient, ILogger<ContentGenerationService> logger)
    {
        _geminiClient = geminiClient ?? throw new ArgumentNullException(nameof(geminiClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string> GenerateContentAsync(string prompt, ResponseSchema schema, string? model = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Generating content with model {Model}", model ?? DefaultModel);

            var result = await _geminiClient.GenerateContentAsync(prompt, schema, model ?? DefaultModel, cancellationToken);

            _logger.LogInformation("Successfully generated content");

            return string.Join("\n", result.Candidates[0].Content.Parts.Select(p => p.Text));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating content");
            throw;
        }
    }
}