using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetWorkloadAccessTokenForJwtResponse
{
    /// <summary>
    /// An opaque token representing the identity of both the workload and the user.
    /// </summary>
    [JsonPropertyName("workloadAccessToken")]
    public required string WorkloadAccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
