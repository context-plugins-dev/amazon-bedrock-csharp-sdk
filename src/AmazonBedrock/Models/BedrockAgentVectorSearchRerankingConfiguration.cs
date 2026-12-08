using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentVectorSearchRerankingConfiguration
{
    /// <summary>
    /// Specifies the type of reranking model to use. Currently, the only supported value is BEDROCK_RERANKING_MODEL.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_RERANKING_MODEL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockRerankingConfiguration")]
    public BedrockAgentVectorSearchBedrockRerankingConfiguration? BedrockRerankingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
