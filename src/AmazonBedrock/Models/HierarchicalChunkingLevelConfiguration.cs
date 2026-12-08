using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HierarchicalChunkingLevelConfiguration
{
    /// <summary>
    /// The maximum number of tokens that a chunk can contain in this layer.
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public required int MaxTokens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
