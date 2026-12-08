using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PolicyGenerationSummary
{
    /// <summary>
    /// The identifier of the policy engine associated with this generation request.
    /// </summary>
    [JsonPropertyName("policyEngineId")]
    public required string PolicyEngineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The customer-assigned name for this policy generation request.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of this policy generation request.
    /// </summary>
    [JsonPropertyName("policyGenerationArn")]
    public required string PolicyGenerationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("resource")]
    public required Resource Resource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when this policy generation request was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when this policy generation was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The current status of this policy generation request.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusPolicyGenerationSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Findings and insights from this policy generation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findings")]
    public string? Findings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
