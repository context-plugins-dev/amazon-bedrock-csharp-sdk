using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeVectorSearchRerankingConfiguration
{
    /// <summary>
    /// The type of reranker model.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_RERANKING_MODEL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockRerankingConfiguration")]
    public BedrockAgentRuntimeVectorSearchBedrockRerankingConfiguration? BedrockRerankingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
