using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SelfManagedConfiguration
{
    /// <summary>
    /// A list of conditions that trigger memory processing.
    /// </summary>
    [JsonPropertyName("triggerConditions")]
    public required IReadOnlyList<TriggerCondition> TriggerConditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("invocationConfiguration")]
    public required InvocationConfiguration InvocationConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of historical messages to include in processing context.
    /// </summary>
    [JsonPropertyName("historicalContextWindowSize")]
    public required int HistoricalContextWindowSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SelfManagedConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TriggerConditions.ValueEquals(other.TriggerConditions)
            && InvocationConfiguration.ValueEquals(other.InvocationConfiguration)
            && HistoricalContextWindowSize.ValueEquals(other.HistoricalContextWindowSize)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TriggerConditions);
        hash.AddValue(InvocationConfiguration);
        hash.AddValue(HistoricalContextWindowSize);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
