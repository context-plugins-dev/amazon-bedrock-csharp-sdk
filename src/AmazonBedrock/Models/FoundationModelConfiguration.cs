using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FoundationModelConfiguration
{
    /// <summary>
    /// The type of foundation model configuration.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeFoundationModelConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockFoundationModelConfiguration")]
    public BedrockAgentRuntimeBedrockFoundationModelConfiguration? BedrockFoundationModelConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mantleFoundationModelConfiguration")]
    public MantleFoundationModelConfiguration? MantleFoundationModelConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
