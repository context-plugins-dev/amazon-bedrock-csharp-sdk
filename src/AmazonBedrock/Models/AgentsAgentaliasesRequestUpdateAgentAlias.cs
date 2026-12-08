using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsAgentaliasesRequestUpdateAgentAlias
{
    /// <summary>
    /// Specifies a new name for the alias.
    /// </summary>
    [JsonPropertyName("agentAliasName")]
    public required string AgentAliasName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a new description for the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Contains details about the routing configuration of the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("routingConfiguration")]
    public IReadOnlyList<AgentAliasRoutingConfigurationListItem>? RoutingConfiguration { get; init; }

    /// <summary>
    /// The invocation state for the agent alias. To pause the agent alias, set the value to REJECT_INVOCATIONS. To start the agent alias running again, set the value to ACCEPT_INVOCATIONS. Use the GetAgentAlias, or ListAgentAliases, operation to get the invocation state of an agent alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliasInvocationState")]
    public AliasInvocationStateAgentsAgentaliasesRequest? AliasInvocationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsAgentaliasesRequestUpdateAgentAlias? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentAliasName.ValueEquals(other.AgentAliasName)
            && Description.ValueEquals(other.Description)
            && RoutingConfiguration.ValueEquals(other.RoutingConfiguration)
            && AliasInvocationState.ValueEquals(other.AliasInvocationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentAliasName);
        hash.AddValue(Description);
        hash.AddValue(RoutingConfiguration);
        hash.AddValue(AliasInvocationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
