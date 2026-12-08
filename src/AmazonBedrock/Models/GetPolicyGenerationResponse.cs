using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetPolicyGenerationResponse
{
    /// <summary>
    /// The identifier of the policy engine associated with this policy generation. This confirms the policy engine context for the generation operation.
    /// </summary>
    [JsonPropertyName("policyEngineId")]
    public required string PolicyEngineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the policy generation request. This matches the generation ID provided in the request and serves as the tracking identifier.
    /// </summary>
    [JsonPropertyName("policyGenerationId")]
    public required string PolicyGenerationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The customer-assigned name for the policy generation request. This helps identify and track generation operations across multiple requests.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the policy generation. This globally unique identifier can be used for tracking, auditing, and cross-service references.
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
    /// The timestamp when the policy generation request was created. This is used for tracking and auditing generation operations and their lifecycle.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the policy generation was last updated. This tracks the progress of the generation process and any status changes.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The current status of the policy generation. This indicates whether the generation is in progress, completed successfully, or failed during processing.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockPolicyGenerationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The findings and results from the policy generation process. This includes any issues, recommendations, validation results, or insights from the generated policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findings")]
    public string? Findings { get; init; }

    /// <summary>
    /// Additional information about the generation status. This provides details about any failures, warnings, or the current state of the generation process.
    /// </summary>
    [JsonPropertyName("statusReasons")]
    public required IReadOnlyList<string> StatusReasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPolicyGenerationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyEngineId.ValueEquals(other.PolicyEngineId)
            && PolicyGenerationId.ValueEquals(other.PolicyGenerationId)
            && Name.ValueEquals(other.Name)
            && PolicyGenerationArn.ValueEquals(other.PolicyGenerationArn)
            && Resource.ValueEquals(other.Resource)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Status.ValueEquals(other.Status)
            && Findings.ValueEquals(other.Findings)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyEngineId);
        hash.AddValue(PolicyGenerationId);
        hash.AddValue(Name);
        hash.AddValue(PolicyGenerationArn);
        hash.AddValue(Resource);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(Findings);
        hash.AddValue(StatusReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
