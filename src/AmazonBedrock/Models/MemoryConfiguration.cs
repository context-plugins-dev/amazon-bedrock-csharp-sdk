using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MemoryConfiguration
{
    /// <summary>
    /// The type of memory that is stored.
    /// </summary>
    [JsonPropertyName("enabledMemoryTypes")]
    public required IReadOnlyList<EnabledMemoryType> EnabledMemoryTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of days the agent is configured to retain the conversational context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageDays")]
    public int? StorageDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionSummaryConfiguration")]
    public SessionSummaryConfiguration? SessionSummaryConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnabledMemoryTypes.ValueEquals(other.EnabledMemoryTypes)
            && StorageDays.ValueEquals(other.StorageDays)
            && SessionSummaryConfiguration.ValueEquals(other.SessionSummaryConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnabledMemoryTypes);
        hash.AddValue(StorageDays);
        hash.AddValue(SessionSummaryConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
