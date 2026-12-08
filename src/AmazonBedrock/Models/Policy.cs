using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Policy
{
    /// <summary>
    /// The unique identifier for the policy. This system-generated identifier consists of the user name plus a 10-character generated suffix and serves as the primary key for policy operations.
    /// </summary>
    [JsonPropertyName("policyId")]
    public required string PolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The customer-assigned immutable name for the policy. This human-readable identifier must be unique within the account and cannot exceed 48 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the policy engine that manages this policy. This establishes the policy engine context for policy evaluation and management.
    /// </summary>
    [JsonPropertyName("policyEngineId")]
    public required string PolicyEngineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the policy was originally created. This is automatically set by the service and used for auditing and lifecycle management.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the policy was last modified. This tracks the most recent changes to the policy configuration or metadata.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the policy. This globally unique identifier can be used for cross-service references and IAM policy statements.
    /// </summary>
    [JsonPropertyName("policyArn")]
    public required string PolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the policy.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantBwjuil Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current enforcement mode of the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enforcementMode")]
    public EnforcementModeVariantJagszc? EnforcementMode { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("definition")]
    public required PolicyDefinition Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable description of the policy's purpose and functionality. Limited to 4,096 characters, this helps administrators understand and manage the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Additional information about the policy status. This provides details about any failures or the current state of the policy lifecycle.
    /// </summary>
    [JsonPropertyName("statusReasons")]
    public required IReadOnlyList<string> StatusReasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Policy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyId.ValueEquals(other.PolicyId)
            && Name.ValueEquals(other.Name)
            && PolicyEngineId.ValueEquals(other.PolicyEngineId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && PolicyArn.ValueEquals(other.PolicyArn)
            && Status.ValueEquals(other.Status)
            && EnforcementMode.ValueEquals(other.EnforcementMode)
            && Definition.ValueEquals(other.Definition)
            && Description.ValueEquals(other.Description)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyId);
        hash.AddValue(Name);
        hash.AddValue(PolicyEngineId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(PolicyArn);
        hash.AddValue(Status);
        hash.AddValue(EnforcementMode);
        hash.AddValue(Definition);
        hash.AddValue(Description);
        hash.AddValue(StatusReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
