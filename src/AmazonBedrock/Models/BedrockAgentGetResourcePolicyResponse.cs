using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentGetResourcePolicyResponse
{
    /// <summary>
    /// The ARN of the knowledge base that the resource policy is associated with.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON-formatted resource policy associated with the knowledge base.
    /// </summary>
    [JsonPropertyName("policy")]
    public required string Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision identifier of the resource policy.
    /// </summary>
    [JsonPropertyName("revisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
