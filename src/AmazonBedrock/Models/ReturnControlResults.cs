using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ReturnControlResults
{
    /// <summary>
    /// The action's invocation ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationId")]
    public string? InvocationId { get; init; }

    /// <summary>
    /// The action invocation result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnControlInvocationResults")]
    public IReadOnlyList<InvocationResultMember>? ReturnControlInvocationResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReturnControlResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvocationId.ValueEquals(other.InvocationId)
            && ReturnControlInvocationResults.ValueEquals(other.ReturnControlInvocationResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvocationId);
        hash.AddValue(ReturnControlInvocationResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
