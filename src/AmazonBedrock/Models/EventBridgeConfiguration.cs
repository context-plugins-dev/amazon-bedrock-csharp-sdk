using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EventBridgeConfiguration
{
    /// <summary>
    /// Event bridge flag.
    /// </summary>
    [JsonPropertyName("eventBridgeEnabled")]
    public required bool EventBridgeEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
