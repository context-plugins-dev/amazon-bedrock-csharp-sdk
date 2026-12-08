using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentVectorSearchBedrockRerankingConfiguration
{
    [JsonPropertyName("modelConfiguration")]
    public required BedrockAgentVectorSearchBedrockRerankingModelConfiguration ModelConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the number of results to return after reranking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRerankedResults")]
    public int? NumberOfRerankedResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfiguration")]
    public BedrockAgentMetadataConfigurationForReranking? MetadataConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
