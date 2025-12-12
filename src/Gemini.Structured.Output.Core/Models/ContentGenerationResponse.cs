namespace Gemini.Structured.Output.Core.Models;

public class ContentGenerationResponse
{
    public List<ContentCandidate> Candidates { get; set; } = new();
    public UsageMetadata UsageMetadata { get; set; } = new();
    public string ModelVersion { get; set; } = string.Empty;
    public string ResponseId { get; set; } = string.Empty;
}

public class ContentCandidate
{
    public Content Content { get; set; } = new();
    public string FinishReason { get; set; } = string.Empty;
    public int Index { get; set; }
}

public class Content
{
    public List<ContentPart> Parts { get; set; } = new();
    public string Role { get; set; } = string.Empty;
}

public class ContentPart
{
    public string Text { get; set; } = string.Empty;
}

public class UsageMetadata
{
    public int PromptTokenCount { get; set; }
    public int CandidatesTokenCount { get; set; }
    public int TotalTokenCount { get; set; }
    public List<PromptTokensDetail> PromptTokensDetails { get; set; } = new();
    public int ThoughtsTokenCount { get; set; }
}

public class PromptTokensDetail
{
    public string Modality { get; set; } = string.Empty;
    public int TokenCount { get; set; }
}