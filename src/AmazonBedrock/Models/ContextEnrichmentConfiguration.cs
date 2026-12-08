using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContextEnrichmentConfiguration
{
    /// <summary>
    /// The method used for context enrichment. It must be Amazon Bedrock foundation models.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "BEDROCK_FOUNDATION_MODEL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockFoundationModelConfiguration")]
    public BedrockFoundationModelContextEnrichmentConfiguration? BedrockFoundationModelConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
