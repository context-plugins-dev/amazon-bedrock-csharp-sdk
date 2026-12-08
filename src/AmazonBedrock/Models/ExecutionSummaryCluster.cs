using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExecutionSummaryCluster
{
    /// <summary>
    /// The unique identifier of the execution summary cluster.
    /// </summary>
    [JsonPropertyName("clusterId")]
    public required int ClusterId { get; init; }

    /// <summary>
    /// The name of the execution pattern cluster.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the execution pattern.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions with this execution pattern.
    /// </summary>
    [JsonPropertyName("affectedSessionCount")]
    public required int AffectedSessionCount { get; init; }

    /// <summary>
    /// The list of sessions with this execution pattern.
    /// </summary>
    [JsonPropertyName("affectedSessions")]
    public required IReadOnlyList<ExecutionSummaryAffectedSession> AffectedSessions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecutionSummaryCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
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
        hash.AddValue(Description);
        hash.AddValue(AffectedSessionCount);
        hash.AddValue(AffectedSessions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
