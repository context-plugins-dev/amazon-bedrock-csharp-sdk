using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentCachePointBlock
{
    /// <summary>
    /// Indicates that the CachePointBlock is of the default type
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "default";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
