using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record VideoSegmentationConfiguration
{
    /// <summary>
    /// The duration in seconds for each video segment. Video files will be divided into chunks of this length for processing.
    /// </summary>
    [JsonPropertyName("fixedLengthDuration")]
    public required int FixedLengthDuration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
