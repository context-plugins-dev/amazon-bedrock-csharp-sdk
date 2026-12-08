using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessTokenUsage
{
    /// <summary>
    /// The number of input tokens consumed.
    /// </summary>
    [JsonPropertyName("inputTokens")]
    public required int InputTokens { get; init; }

    /// <summary>
    /// The number of output tokens generated.
    /// </summary>
    [JsonPropertyName("outputTokens")]
    public required int OutputTokens { get; init; }

    /// <summary>
    /// The total number of tokens consumed.
    /// </summary>
    [JsonPropertyName("totalTokens")]
    public required int TotalTokens { get; init; }

    /// <summary>
    /// The number of input tokens read from cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheReadInputTokens")]
    public int? CacheReadInputTokens { get; init; }

    /// <summary>
    /// The number of input tokens written to cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheWriteInputTokens")]
    public int? CacheWriteInputTokens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
