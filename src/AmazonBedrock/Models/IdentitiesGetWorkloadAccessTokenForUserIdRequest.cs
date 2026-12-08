using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesGetWorkloadAccessTokenForUserIdRequest
{
    /// <summary>
    /// The name of the workload from which you want to retrieve the access token.
    /// </summary>
    [JsonPropertyName("workloadName")]
    public required string WorkloadName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user for whom you are retrieving the access token.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
