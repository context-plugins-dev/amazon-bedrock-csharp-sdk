using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConditionResultEvent
{
    /// <summary>
    /// The name of the condition node that evaluated the conditions.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the condition evaluation occurred.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// A list of conditions that were satisfied during the evaluation.
    /// </summary>
    [JsonPropertyName("satisfiedConditions")]
    public required IReadOnlyList<SatisfiedCondition> SatisfiedConditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionResultEvent? other)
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
