using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CacheDetail
{
    /// <summary>
    /// TTL duration for these cached tokens
    /// </summary>
    [JsonPropertyName("ttl")]
    public required Ttl Ttl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of tokens written to cache with this TTL (cache creation tokens)
    /// </summary>
    [JsonPropertyName("inputTokens")]
    public required int InputTokens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
