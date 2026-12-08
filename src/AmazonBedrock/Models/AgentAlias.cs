using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentAlias
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the alias of the agent.
    /// </summary>
    [JsonPropertyName("agentAliasId")]
    public required string AgentAliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the alias of the agent.
    /// </summary>
    [JsonPropertyName("agentAliasName")]
    public required string AgentAliasName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the alias of the agent.
    /// </summary>
    [JsonPropertyName("agentAliasArn")]
    public required string AgentAliasArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The description of the alias of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Contains details about the routing configuration of the alias.
    /// </summary>
    [JsonPropertyName("routingConfiguration")]
    public required IReadOnlyList<AgentAliasRoutingConfigurationListItem> RoutingConfiguration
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
    /// Contains details about the history of the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentAliasHistoryEvents")]
    public IReadOnlyList<AgentAliasHistoryEvent>? AgentAliasHistoryEvents { get; init; }

    /// <summary>
    /// The status of the alias of the agent and whether it is ready for use. The following statuses are possible: CREATING – The agent alias is being created. PREPARED – The agent alias is finished being created or updated and is ready to be invoked. FAILED – The agent alias API operation failed. UPDATING – The agent alias is being updated. DELETING – The agent alias is being deleted. DISSOCIATED - The agent alias has no version associated with it.
    /// </summary>
    [JsonPropertyName("agentAliasStatus")]
    public required AgentAliasStatus AgentAliasStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information on the failure of Provisioned Throughput assigned to an agent alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The invocation state for the agent alias. If the agent alias is running, the value is ACCEPT_INVOCATIONS. If the agent alias is paused, the value is REJECT_INVOCATIONS. Use the UpdateAgentAlias operation to change the invocation state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliasInvocationState")]
    public AliasInvocationState? AliasInvocationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentAlias? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentId.ValueEquals(other.AgentId)
            && AgentAliasId.ValueEquals(other.AgentAliasId)
            && AgentAliasName.ValueEquals(other.AgentAliasName)
            && AgentAliasArn.ValueEquals(other.AgentAliasArn)
            && ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && RoutingConfiguration.ValueEquals(other.RoutingConfiguration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AgentAliasHistoryEvents.ValueEquals(other.AgentAliasHistoryEvents)
            && AgentAliasStatus.ValueEquals(other.AgentAliasStatus)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && AliasInvocationState.ValueEquals(other.AliasInvocationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentId);
        hash.AddValue(AgentAliasId);
        hash.AddValue(AgentAliasName);
        hash.AddValue(AgentAliasArn);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(RoutingConfiguration);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AgentAliasHistoryEvents);
        hash.AddValue(AgentAliasStatus);
        hash.AddValue(FailureReasons);
        hash.AddValue(AliasInvocationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
