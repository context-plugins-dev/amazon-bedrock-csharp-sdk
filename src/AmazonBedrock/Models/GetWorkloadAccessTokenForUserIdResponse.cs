using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetWorkloadAccessTokenForUserIdResponse
{
    /// <summary>
    /// The access token for the specified workload.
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
