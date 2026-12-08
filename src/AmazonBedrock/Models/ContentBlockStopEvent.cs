using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContentBlockStopEvent
{
    /// <summary>
    /// The index for a content block.
    /// </summary>
    [JsonPropertyName("contentBlockIndex")]
    public required int ContentBlockIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
