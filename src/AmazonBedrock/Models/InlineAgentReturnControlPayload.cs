using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InlineAgentReturnControlPayload
{
    /// <summary>
    /// A list of objects that contain information about the parameters and inputs that need to be sent into the API operation or function, based on what the agent determines from its session with the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationInputs")]
    public IReadOnlyList<InvocationInputMember>? InvocationInputs { get; init; }

    /// <summary>
    /// The identifier of the action group invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationId")]
    public string? InvocationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineAgentReturnControlPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvocationInputs.ValueEquals(other.InvocationInputs)
            && InvocationId.ValueEquals(other.InvocationId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvocationInputs);
        hash.AddValue(InvocationId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
