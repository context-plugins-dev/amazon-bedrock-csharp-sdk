using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContentBlockDeltaEvent
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("delta")]
    public required ContentBlockDelta Delta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The block index for a content block delta event.
    /// </summary>
    [JsonPropertyName("contentBlockIndex")]
    public required int ContentBlockIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
