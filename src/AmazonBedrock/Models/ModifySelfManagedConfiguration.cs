using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModifySelfManagedConfiguration
{
    /// <summary>
    /// The updated list of conditions that trigger memory processing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerConditions")]
    public IReadOnlyList<TriggerConditionInput>? TriggerConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationConfiguration")]
    public ModifyInvocationConfigurationInput? InvocationConfiguration { get; init; }

    /// <summary>
    /// The updated number of historical messages to include in processing context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historicalContextWindowSize")]
    public int? HistoricalContextWindowSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifySelfManagedConfiguration? other)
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
