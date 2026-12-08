using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record VectorSearchRerankingConfiguration
{
    /// <summary>
    /// The type of reranking to apply to vector search results. Currently, the only supported value is BEDROCK, which uses Amazon Bedrock foundation models for reranking.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_RERANKING_MODEL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockRerankingConfiguration")]
    public VectorSearchBedrockRerankingConfiguration? BedrockRerankingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
