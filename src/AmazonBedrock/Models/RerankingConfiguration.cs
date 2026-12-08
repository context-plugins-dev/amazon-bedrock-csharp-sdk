using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RerankingConfiguration
{
    /// <summary>
    /// The type of reranker that the configurations apply to.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_RERANKING_MODEL";

    [JsonPropertyName("bedrockRerankingConfiguration")]
    public required BedrockRerankingConfiguration BedrockRerankingConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
