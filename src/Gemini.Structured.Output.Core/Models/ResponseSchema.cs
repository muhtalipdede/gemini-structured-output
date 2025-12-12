using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gemini.Structured.Output.Core.Models;

public class ResponseSchema
{
    public string Type { get; set; } = "object";
    public Dictionary<string, PropertyDefinition>? Properties { get; set; }
    public string[]? Required { get; set; }
    public string? Description { get; set; }
    
    public JsonElement ToJsonElement()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        });
        
        return JsonSerializer.Deserialize<JsonElement>(json);
    }
}

public class PropertyDefinition
{
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ArrayDefinition? Items { get; set; }
    public string? Ref { get; set; }
}

public class ArrayDefinition
{
    public string? Ref { get; set; }
    public string? Type { get; set; }
}