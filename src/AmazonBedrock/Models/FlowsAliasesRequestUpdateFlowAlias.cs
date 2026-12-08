using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowsAliasesRequestUpdateFlowAlias
{
    /// <summary>
    /// The name of the alias.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Contains information about the version to which to map the alias.
    /// </summary>
    [JsonPropertyName("routingConfiguration")]
    public required IReadOnlyList<FlowAliasRoutingConfigurationListItem> RoutingConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("concurrencyConfiguration")]
    public FlowAliasConcurrencyConfiguration? ConcurrencyConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowsAliasesRequestUpdateFlowAlias? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RoutingConfiguration.ValueEquals(other.RoutingConfiguration)
            && ConcurrencyConfiguration.ValueEquals(other.ConcurrencyConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RoutingConfiguration);
        hash.AddValue(ConcurrencyConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
