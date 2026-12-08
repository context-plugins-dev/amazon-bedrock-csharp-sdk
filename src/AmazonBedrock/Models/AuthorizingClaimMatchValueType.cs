using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AuthorizingClaimMatchValueType
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("claimMatchValue")]
    public required ClaimMatchValueType ClaimMatchValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Defines the relationship between the claim field value and the value or values you're matching for.
    /// </summary>
    [JsonPropertyName("claimMatchOperator")]
    public required ClaimMatchOperator ClaimMatchOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
