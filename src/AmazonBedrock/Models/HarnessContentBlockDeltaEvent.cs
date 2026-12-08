using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessContentBlockDeltaEvent
{
    /// <summary>
    /// The index of the content block being updated.
    /// </summary>
    [JsonPropertyName("contentBlockIndex")]
    public required int ContentBlockIndex { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("delta")]
    public required HarnessContentBlockDelta Delta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
