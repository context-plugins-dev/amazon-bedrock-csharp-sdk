using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ManagedSearchBedrockRerankingConfiguration
{
    [JsonPropertyName("modelConfiguration")]
    public required ManagedSearchBedrockRerankingModelConfiguration ModelConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of results to return after reranking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRerankedResults")]
    public int? NumberOfRerankedResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfiguration")]
    public BedrockAgentRuntimeMetadataConfigurationForReranking? MetadataConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
