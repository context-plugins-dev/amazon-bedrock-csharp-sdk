using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdatePolicyEngineResponse
{
    /// <summary>
    /// The unique identifier of the updated policy engine.
    /// </summary>
    [JsonPropertyName("policyEngineId")]
    public required string PolicyEngineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the updated policy engine.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The original creation timestamp of the policy engine.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the policy engine was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The ARN of the updated policy engine.
    /// </summary>
    [JsonPropertyName("policyEngineArn")]
    public required string PolicyEngineArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the updated policy engine.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdatePolicyEngineResponse Status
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
    /// The updated description of the policy engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Additional information about the update status.
    /// </summary>
    [JsonPropertyName("statusReasons")]
    public required IReadOnlyList<string> StatusReasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePolicyEngineResponse? other)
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
