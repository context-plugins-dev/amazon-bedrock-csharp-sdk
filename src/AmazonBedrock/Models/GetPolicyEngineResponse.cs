using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetPolicyEngineResponse
{
    /// <summary>
    /// The unique identifier of the retrieved policy engine. This matches the policy engine ID provided in the request and serves as the system identifier.
    /// </summary>
    [JsonPropertyName("policyEngineId")]
    public required string PolicyEngineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The customer-assigned name of the policy engine. This is the human-readable identifier that was specified when the policy engine was created.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the policy engine was originally created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the policy engine was last modified. This tracks the most recent changes to the policy engine configuration.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the policy engine. This globally unique identifier can be used for cross-service references and IAM policy statements.
    /// </summary>
    [JsonPropertyName("policyEngineArn")]
    public required string PolicyEngineArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the policy engine.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantMuzncd Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the policy engine data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// The human-readable description of the policy engine's purpose and scope. This helps administrators understand the policy engine's role in governance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Additional information about the policy engine status. This provides details about any failures or the current state of the policy engine.
    /// </summary>
    [JsonPropertyName("statusReasons")]
    public required IReadOnlyList<string> StatusReasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPolicyEngineResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyEngineId.ValueEquals(other.PolicyEngineId)
            && Name.ValueEquals(other.Name)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && PolicyEngineArn.ValueEquals(other.PolicyEngineArn)
            && Status.ValueEquals(other.Status)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && Description.ValueEquals(other.Description)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyEngineId);
        hash.AddValue(Name);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(PolicyEngineArn);
        hash.AddValue(Status);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(Description);
        hash.AddValue(StatusReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
