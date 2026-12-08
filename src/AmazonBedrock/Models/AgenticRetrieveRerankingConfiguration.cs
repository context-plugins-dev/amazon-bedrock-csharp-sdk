using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveRerankingConfiguration
{
    /// <summary>
    /// The type of reranking configuration.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_RERANKING_MODEL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockRerankingConfiguration")]
    public AgenticRetrieveBedrockRerankingConfiguration? BedrockRerankingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
