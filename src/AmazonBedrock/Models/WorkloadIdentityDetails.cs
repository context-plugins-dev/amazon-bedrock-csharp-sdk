using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record WorkloadIdentityDetails
{
    /// <summary>
    /// The ARN associated with the workload identity.
    /// </summary>
    [JsonPropertyName("workloadIdentityArn")]
    public required string WorkloadIdentityArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
