using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InsightRootCause
{
    /// <summary>
    /// A generated label for the root cause.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An explanation of how the root cause leads to the failures in the insight.
    /// </summary>
    [JsonPropertyName("explanation")]
    public required string Explanation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of distinct sessions affected by the root cause. A session can be affected by more than one root cause of the same insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("affectedSessionCount")]
    public int? AffectedSessionCount { get; init; }

    /// <summary>
    /// A suggested change to the agent that addresses the root cause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestedFix")]
    public string? SuggestedFix { get; init; }

    /// <summary>
    /// A sample of up to 10 sessions affected by the root cause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleSessions")]
    public IReadOnlyList<SampleSession>? SampleSessions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsightRootCause? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Explanation.ValueEquals(other.Explanation)
            && AffectedSessionCount.ValueEquals(other.AffectedSessionCount)
            && SuggestedFix.ValueEquals(other.SuggestedFix)
            && SampleSessions.ValueEquals(other.SampleSessions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Explanation);
        hash.AddValue(AffectedSessionCount);
        hash.AddValue(SuggestedFix);
        hash.AddValue(SampleSessions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
