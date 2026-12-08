using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record InsightsFailureSignal
{
    /// <summary>
    /// The failure category classification for this signal.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryAmazonBedrockEvaluationsApi Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The evidence supporting the failure detection.
    /// </summary>
    [JsonPropertyName("evidence")]
    public required string Evidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The confidence score of the failure detection.
    /// </summary>
    [JsonPropertyName("confidence")]
    public required double Confidence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
