using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessStreamMetrics
{
    /// <summary>
    /// The end-to-end latency of the invocation in milliseconds.
    /// </summary>
    [JsonPropertyName("latencyMs")]
    public required int LatencyMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
