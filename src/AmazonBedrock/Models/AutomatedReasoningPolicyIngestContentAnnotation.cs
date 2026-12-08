using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyIngestContentAnnotation
{
    /// <summary>
    /// The new content to be analyzed and incorporated into the policy, such as additional documents or rule descriptions.
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
