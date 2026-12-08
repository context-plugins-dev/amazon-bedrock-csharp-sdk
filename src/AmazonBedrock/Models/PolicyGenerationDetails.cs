using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PolicyGenerationDetails
{
    /// <summary>
    /// The unique identifier for this policy generation request.
    /// </summary>
    [JsonPropertyName("policyGenerationId")]
    public required string PolicyGenerationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for this generated policy asset within the policy generation request.
    /// </summary>
    [JsonPropertyName("policyGenerationAssetId")]
    public required string PolicyGenerationAssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
