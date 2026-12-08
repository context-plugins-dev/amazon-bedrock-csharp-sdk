using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TextToSqlConfiguration
{
    /// <summary>
    /// The type of resource to use in transformation.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "KNOWLEDGE_BASE";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBaseConfiguration")]
    public TextToSqlKnowledgeBaseConfiguration? KnowledgeBaseConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
