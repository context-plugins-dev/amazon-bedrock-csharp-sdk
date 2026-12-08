using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentAliasSummary
{
    /// <summary>
    /// Contains details about
    /// </summary>
    [JsonPropertyName("agentAliasId")]
    public required string AgentAliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the alias.
    /// </summary>
    [JsonPropertyName("agentAliasName")]
    public required string AgentAliasName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Contains details about the version of the agent with which the alias is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("routingConfiguration")]
    public IReadOnlyList<AgentAliasRoutingConfigurationListItem>? RoutingConfiguration { get; init; }

    /// <summary>
    /// The status of the alias.
    /// </summary>
    [JsonPropertyName("agentAliasStatus")]
    public required AgentAliasStatusVariantZxoumc AgentAliasStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the alias of the agent was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the alias was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The invocation state for the agent alias. If the agent alias is running, the value is ACCEPT_INVOCATIONS. If the agent alias is paused, the value is REJECT_INVOCATIONS. Use the UpdateAgentAlias operation to change the invocation state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliasInvocationState")]
    public AliasInvocationState? AliasInvocationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentAliasSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentAliasId.ValueEquals(other.AgentAliasId)
            && AgentAliasName.ValueEquals(other.AgentAliasName)
            && Description.ValueEquals(other.Description)
            && RoutingConfiguration.ValueEquals(other.RoutingConfiguration)
            && AgentAliasStatus.ValueEquals(other.AgentAliasStatus)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AliasInvocationState.ValueEquals(other.AliasInvocationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentAliasId);
        hash.AddValue(AgentAliasName);
        hash.AddValue(Description);
        hash.AddValue(RoutingConfiguration);
        hash.AddValue(AgentAliasStatus);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AliasInvocationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
