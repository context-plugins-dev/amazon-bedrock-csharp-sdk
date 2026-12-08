using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record HarnessMemoryConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCoreMemoryConfiguration")]
    public HarnessAgentCoreMemoryConfiguration? AgentCoreMemoryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedMemoryConfiguration")]
    public HarnessManagedMemoryConfiguration? ManagedMemoryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabled")]
    public IReadOnlyDictionary<string, JsonElement>? Disabled
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessMemoryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentCoreMemoryConfiguration.ValueEquals(other.AgentCoreMemoryConfiguration)
            && ManagedMemoryConfiguration.ValueEquals(other.ManagedMemoryConfiguration)
            && Disabled.ValueEquals(other.Disabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentCoreMemoryConfiguration);
        hash.AddValue(ManagedMemoryConfiguration);
        hash.AddValue(Disabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
