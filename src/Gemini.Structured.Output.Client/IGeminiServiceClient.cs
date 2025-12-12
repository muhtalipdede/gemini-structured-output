using Gemini.Structured.Output.Core.Models;

namespace Gemini.Structured.Output.Client;

public interface IGeminiServiceClient
{
    Task<ContentGenerationResponse> GenerateContentAsync(string prompt, ResponseSchema responseSchema, string model = "gemini-2.5-flash", CancellationToken cancellationToken = default);
}