using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SamplingConfig
{
    /// <summary>
    /// The percentage of agent traces to sample for evaluation, ranging from 0.01% to 100%.
    /// </summary>
    [JsonPropertyName("samplingPercentage")]
    public required double SamplingPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
