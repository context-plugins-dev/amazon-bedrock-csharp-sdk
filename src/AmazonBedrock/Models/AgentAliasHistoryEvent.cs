using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgentAliasHistoryEvent
{
    /// <summary>
    /// Contains details about the version of the agent with which the alias is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("routingConfiguration")]
    public IReadOnlyList<AgentAliasRoutingConfigurationListItem>? RoutingConfiguration { get; init; }

    /// <summary>
    /// The date that the alias stopped being associated to the version in the routingConfiguration object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The date that the alias began being associated to the version in the routingConfiguration object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentAliasHistoryEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoutingConfiguration.ValueEquals(other.RoutingConfiguration)
            && EndDate.ValueEquals(other.EndDate)
            && StartDate.ValueEquals(other.StartDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoutingConfiguration);
        hash.AddValue(EndDate);
        hash.AddValue(StartDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
