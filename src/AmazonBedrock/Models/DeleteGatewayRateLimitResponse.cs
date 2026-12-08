using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteGatewayRateLimitResponse
{
    /// <summary>
    /// The unique identifier of the deleted rate limit.
    /// </summary>
    [JsonPropertyName("rateLimitId")]
    public required string RateLimitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the rate limit deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteGatewayRateLimitResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
