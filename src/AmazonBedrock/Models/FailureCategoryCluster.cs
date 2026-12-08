using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FailureCategoryCluster
{
    /// <summary>
    /// The unique identifier of the failure category cluster.
    /// </summary>
    [JsonPropertyName("clusterId")]
    public required int ClusterId { get; init; }

    /// <summary>
    /// The name of the failure category.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the failure category pattern.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of sessions affected by this failure category.
    /// </summary>
    [JsonPropertyName("affectedSessionCount")]
    public required int AffectedSessionCount { get; init; }

    /// <summary>
    /// The list of failure subcategories within this category.
    /// </summary>
    [JsonPropertyName("subCategories")]
    public required IReadOnlyList<FailureSubCategoryCluster> SubCategories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FailureCategoryCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AffectedSessionCount.ValueEquals(other.AffectedSessionCount)
            && SubCategories.ValueEquals(other.SubCategories)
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
        hash.AddValue(SubCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
