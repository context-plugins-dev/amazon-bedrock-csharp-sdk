using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteRecommendationResponse
{
    /// <summary>
    /// The unique identifier of the deleted recommendation.
    /// </summary>
    [JsonPropertyName("recommendationId")]
    public required string RecommendationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the recommendation deletion operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockRecommendationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
