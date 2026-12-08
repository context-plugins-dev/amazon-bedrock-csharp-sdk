using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SemanticChunkingConfiguration
{
    /// <summary>
    /// The maximum number of tokens that a chunk can contain.
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public required int MaxTokens { get; init; }

    /// <summary>
    /// The buffer size.
    /// </summary>
    [JsonPropertyName("bufferSize")]
    public required int BufferSize { get; init; }

    /// <summary>
    /// The dissimilarity threshold for splitting chunks.
    /// </summary>
    [JsonPropertyName("breakpointPercentileThreshold")]
    public required int BreakpointPercentileThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
