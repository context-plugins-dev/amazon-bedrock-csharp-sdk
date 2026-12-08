using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContentBlockStartEvent
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("start")]
    public required ContentBlockStart Start
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The index for a content block start event.
    /// </summary>
    [JsonPropertyName("contentBlockIndex")]
    public required int ContentBlockIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
