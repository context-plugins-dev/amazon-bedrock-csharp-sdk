using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceConditionNodeResultEvent
{
    /// <summary>
    /// The name of the condition node.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the trace was returned.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// An array of objects containing information about the conditions that were satisfied.
    /// </summary>
    [JsonPropertyName("satisfiedConditions")]
    public required IReadOnlyList<FlowTraceCondition> SatisfiedConditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowTraceConditionNodeResultEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeName.ValueEquals(other.NodeName)
            && Timestamp.ValueEquals(other.Timestamp)
            && SatisfiedConditions.ValueEquals(other.SatisfiedConditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeName);
        hash.AddValue(Timestamp);
        hash.AddValue(SatisfiedConditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
