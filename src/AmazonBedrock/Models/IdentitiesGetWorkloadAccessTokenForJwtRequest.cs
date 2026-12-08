using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesGetWorkloadAccessTokenForJwtRequest
{
    /// <summary>
    /// The unique identifier for the registered workload.
    /// </summary>
    [JsonPropertyName("workloadName")]
    public required string WorkloadName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth 2.0 token issued by the user's identity provider.
    /// </summary>
    [JsonPropertyName("userToken")]
    public required string UserToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
