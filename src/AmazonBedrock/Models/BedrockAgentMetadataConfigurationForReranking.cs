using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentMetadataConfigurationForReranking
{
    /// <summary>
    /// The mode for selecting metadata fields for reranking.
    /// </summary>
    [JsonPropertyName("selectionMode")]
    public required SelectionModeAmazonBedrockFlowsApi SelectionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectiveModeConfiguration")]
    public BedrockAgentRerankingMetadataSelectiveModeConfiguration? SelectiveModeConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
