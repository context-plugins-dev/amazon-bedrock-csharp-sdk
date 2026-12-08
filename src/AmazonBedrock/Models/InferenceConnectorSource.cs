using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InferenceConnectorSource
{
    /// <summary>
    /// The identifier for the inference connector (for example, bedrock-mantle, openai, or anthropic).
    /// </summary>
    [JsonPropertyName("connectorId")]
    public required string ConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
