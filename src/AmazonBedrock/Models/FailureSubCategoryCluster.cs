using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FailureSubCategoryCluster
{
    /// <summary>
    /// The unique identifier of the failure subcategory cluster.
    /// </summary>
    [JsonPropertyName("clusterId")]
    public required int ClusterId { get; init; }

    /// <summary>
    /// The name of the failure subcategory.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the failure subcategory pattern.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions affected by this failure subcategory.
    /// </summary>
    [JsonPropertyName("affectedSessionCount")]
    public required int AffectedSessionCount { get; init; }

    /// <summary>
    /// The list of root cause clusters identified within this subcategory.
    /// </summary>
    [JsonPropertyName("rootCauses")]
    public required IReadOnlyList<RootCauseCluster> RootCauses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FailureSubCategoryCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AffectedSessionCount.ValueEquals(other.AffectedSessionCount)
            && RootCauses.ValueEquals(other.RootCauses)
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
        hash.AddValue(RootCauses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
