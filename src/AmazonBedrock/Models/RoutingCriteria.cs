using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RoutingCriteria
{
    /// <summary>
    /// The criteria's response quality difference.
    /// </summary>
    [JsonPropertyName("responseQualityDifference")]
    public required double ResponseQualityDifference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
