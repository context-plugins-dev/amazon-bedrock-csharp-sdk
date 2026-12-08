using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentActionGroup
{
    /// <summary>
    /// The unique identifier of the agent to which the action group belongs.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the agent to which the action group belongs.
    /// </summary>
    [JsonPropertyName("agentVersion")]
    public required string AgentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the action group.
    /// </summary>
    [JsonPropertyName("actionGroupId")]
    public required string ActionGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the action group.
    /// </summary>
    [JsonPropertyName("actionGroupName")]
    public required string ActionGroupName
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
    /// The description of the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The time at which the action group was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the action group was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// If this field is set as AMAZON.UserInput, the agent can request the user for additional information when trying to complete a task. The description, apiSchema, and actionGroupExecutor fields must be blank for this action group. During orchestration, if the agent determines that it needs to invoke an API in an action group, but doesn't have enough information to complete the API request, it will invoke this action group instead and return an Observation reprompting the user for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentActionSignature")]
    public ParentActionSignature? ParentActionSignature { get; init; }

    /// <summary>
    /// The configuration settings for a computer use action. Computer use is a new Anthropic Claude model capability (in beta) available with Claude 3.7 Sonnet and Claude 3.5 Sonnet v2 only. For more information, see Configure an Amazon Bedrock Agent to complete tasks with computer use tools.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentActionGroupSignatureParams")]
    public IReadOnlyDictionary<string, string>? ParentActionGroupSignatureParams
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupExecutor")]
    public ActionGroupExecutor? ActionGroupExecutor { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiSchema")]
    public ApiSchema? ApiSchema { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionSchema")]
    public FunctionSchema? FunctionSchema { get; init; }

    /// <summary>
    /// Specifies whether the action group is available for the agent to invoke or not when sending an InvokeAgent request.
    /// </summary>
    [JsonPropertyName("actionGroupState")]
    public required ActionGroupState ActionGroupState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentActionGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentId.ValueEquals(other.AgentId)
            && AgentVersion.ValueEquals(other.AgentVersion)
            && ActionGroupId.ValueEquals(other.ActionGroupId)
            && ActionGroupName.ValueEquals(other.ActionGroupName)
            && ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ParentActionSignature.ValueEquals(other.ParentActionSignature)
            && ParentActionGroupSignatureParams.ValueEquals(other.ParentActionGroupSignatureParams)
            && ActionGroupExecutor.ValueEquals(other.ActionGroupExecutor)
            && ApiSchema.ValueEquals(other.ApiSchema)
            && FunctionSchema.ValueEquals(other.FunctionSchema)
            && ActionGroupState.ValueEquals(other.ActionGroupState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentId);
        hash.AddValue(AgentVersion);
        hash.AddValue(ActionGroupId);
        hash.AddValue(ActionGroupName);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ParentActionSignature);
        hash.AddValue(ParentActionGroupSignatureParams);
        hash.AddValue(ActionGroupExecutor);
        hash.AddValue(ApiSchema);
        hash.AddValue(FunctionSchema);
        hash.AddValue(ActionGroupState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
