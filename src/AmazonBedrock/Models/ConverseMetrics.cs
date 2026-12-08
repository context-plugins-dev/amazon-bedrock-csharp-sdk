using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConverseMetrics
{
    /// <summary>
    /// The latency of the call to Converse, in milliseconds.
    /// </summary>
    [JsonPropertyName("latencyMs")]
    public required int LatencyMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
