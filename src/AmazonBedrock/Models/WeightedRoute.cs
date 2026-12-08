using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record WeightedRoute
{
    /// <summary>
    /// The traffic split entries defining how traffic is distributed between targets.
    /// </summary>
    [JsonPropertyName("trafficSplit")]
    public required IReadOnlyList<TargetTrafficSplitEntry> TrafficSplit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WeightedRoute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrafficSplit.ValueEquals(other.TrafficSplit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrafficSplit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
