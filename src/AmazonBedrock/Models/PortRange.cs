using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PortRange
{
    /// <summary>
    /// The first port in the inclusive range.
    /// </summary>
    [JsonPropertyName("from")]
    public required int From { get; init; }

    /// <summary>
    /// The last port in the inclusive range.
    /// </summary>
    [JsonPropertyName("to")]
    public required int To { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
