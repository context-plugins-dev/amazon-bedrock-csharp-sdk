using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CustomClaimValidationType
{
    /// <summary>
    /// The name of the custom claim field to check.
    /// </summary>
    [JsonPropertyName("inboundTokenClaimName")]
    public required string InboundTokenClaimName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the claim value to check for. Use STRING if you want to find an exact match to a string you define. Use STRING_ARRAY if you want to fnd a match to at least one value in an array you define.
    /// </summary>
    [JsonPropertyName("inboundTokenClaimValueType")]
    public required InboundTokenClaimValueType InboundTokenClaimValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authorizingClaimMatchValue")]
    public required AuthorizingClaimMatchValueType AuthorizingClaimMatchValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
