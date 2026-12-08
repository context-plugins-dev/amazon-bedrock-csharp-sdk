using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ResourcePolicyRequest
{
    /// <summary>
    /// The ARN of the Bedrock resource to which this resource policy applies.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON string representing the Bedrock resource policy.
    /// </summary>
    [JsonPropertyName("resourcePolicy")]
    public required string ResourcePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
