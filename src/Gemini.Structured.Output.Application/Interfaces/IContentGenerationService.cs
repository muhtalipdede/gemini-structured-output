using Gemini.Structured.Output.Core.Models;

namespace Gemini.Structured.Output.Application.Interfaces;

public interface IContentGenerationService
{
    Task<string> GenerateContentAsync(string prompt, ResponseSchema schema, string? model = null, CancellationToken cancellationToken = default);
}