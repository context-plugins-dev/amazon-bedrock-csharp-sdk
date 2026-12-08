using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConverseStreamMetrics
{
    /// <summary>
    /// The latency for the streaming request, in milliseconds.
    /// </summary>
    [JsonPropertyName("latencyMs")]
    public required int LatencyMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
