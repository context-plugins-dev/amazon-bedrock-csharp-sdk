using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Insight
{
    /// <summary>
    /// The unique identifier of the insight to run.
    /// </summary>
    [JsonPropertyName("insightId")]
    public required string InsightId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
