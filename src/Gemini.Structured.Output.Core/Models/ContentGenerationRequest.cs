namespace Gemini.Structured.Output.Core.Models;

public class ContentGenerationRequest
{
    public string Prompt { get; set; } = string.Empty;
    public ResponseSchema Schema { get; set; } = new();
    public string? Model { get; set; }
}