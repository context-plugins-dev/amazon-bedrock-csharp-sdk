using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessContentBlockStartEvent
{
    /// <summary>
    /// The index of the content block within the message.
    /// </summary>
    [JsonPropertyName("contentBlockIndex")]
    public required int ContentBlockIndex { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("start")]
    public required HarnessContentBlockStart Start
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
