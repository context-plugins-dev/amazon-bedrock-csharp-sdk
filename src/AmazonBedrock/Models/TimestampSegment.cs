using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TimestampSegment
{
    /// <summary>
    /// Start timestamp in milliseconds
    /// </summary>
    [JsonPropertyName("startTimeMillis")]
    public required int StartTimeMillis { get; init; }

    /// <summary>
    /// End timestamp in milliseconds
    /// </summary>
    [JsonPropertyName("endTimeMillis")]
    public required int EndTimeMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
