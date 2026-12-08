using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RootCauseCluster
{
    /// <summary>
    /// The unique identifier of the root cause cluster.
    /// </summary>
    [JsonPropertyName("clusterId")]
    public required int ClusterId { get; init; }

    /// <summary>
    /// The name of the root cause cluster.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The root cause explanation for this cluster of failures.
    /// </summary>
    [JsonPropertyName("rootCause")]
    public required string RootCause
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The recommended fix for this root cause.
    /// </summary>
    [JsonPropertyName("recommendation")]
    public required string Recommendation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions affected by this root cause.
    /// </summary>
    [JsonPropertyName("affectedSessionCount")]
    public required int AffectedSessionCount { get; init; }

    /// <summary>
    /// The list of sessions affected by this root cause.
    /// </summary>
    [JsonPropertyName("affectedSessions")]
    public required IReadOnlyList<AffectedSession> AffectedSessions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RootCauseCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && Name.ValueEquals(other.Name)
            && RootCause.ValueEquals(other.RootCause)
            && Recommendation.ValueEquals(other.Recommendation)
            && AffectedSessionCount.ValueEquals(other.AffectedSessionCount)
            && AffectedSessions.ValueEquals(other.AffectedSessions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(Name);
        hash.AddValue(RootCause);
        hash.AddValue(Recommendation);
        hash.AddValue(AffectedSessionCount);
        hash.AddValue(AffectedSessions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
