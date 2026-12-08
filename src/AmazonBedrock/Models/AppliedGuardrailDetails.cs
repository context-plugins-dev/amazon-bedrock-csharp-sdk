using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AppliedGuardrailDetails
{
    /// <summary>
    /// The unique ID of the guardrail that was applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailId")]
    public string? GuardrailId { get; init; }

    /// <summary>
    /// The version of the guardrail that was applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailVersion")]
    public string? GuardrailVersion { get; init; }

    /// <summary>
    /// The ARN of the guardrail that was applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailArn")]
    public string? GuardrailArn { get; init; }

    /// <summary>
    /// The origin of how the guardrail was applied. This can be either requested at the API level or enforced at the account or organization level as a default guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailOrigin")]
    public IReadOnlyList<GuardrailOrigin>? GuardrailOrigin { get; init; }

    /// <summary>
    /// The ownership type of the guardrail, indicating whether it is owned by the requesting account or is a cross-account guardrail shared from another AWS account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailOwnership")]
    public GuardrailOwnership? GuardrailOwnership { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppliedGuardrailDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GuardrailId.ValueEquals(other.GuardrailId)
            && GuardrailVersion.ValueEquals(other.GuardrailVersion)
            && GuardrailArn.ValueEquals(other.GuardrailArn)
            && GuardrailOrigin.ValueEquals(other.GuardrailOrigin)
            && GuardrailOwnership.ValueEquals(other.GuardrailOwnership)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GuardrailId);
        hash.AddValue(GuardrailVersion);
        hash.AddValue(GuardrailArn);
        hash.AddValue(GuardrailOrigin);
        hash.AddValue(GuardrailOwnership);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
