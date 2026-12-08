using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsAgentversionsActiongroupsActionGroupIdRequest
{
    /// <summary>
    /// Specifies a new name for the action group.
    /// </summary>
    [JsonPropertyName("actionGroupName")]
    public required string ActionGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a new name for the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Update the built-in or computer use action for this action group. If you specify a value, you must leave the description, apiSchema, and actionGroupExecutor fields empty for this action group. To allow your agent to request the user for additional information when trying to complete a task, set this field to AMAZON.UserInput. To allow your agent to generate, run, and troubleshoot code when trying to complete a task, set this field to AMAZON.CodeInterpreter. To allow your agent to use an Anthropic computer use tool, specify one of the following values. Computer use is a new Anthropic Claude mod
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentActionGroupSignature")]
    public ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest? ParentActionGroupSignature { get; init; }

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
    /// Specifies whether the action group is available for the agent to invoke or not when sending an InvokeAgent request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupState")]
    public ActionGroupState? ActionGroupState { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsAgentversionsActiongroupsActionGroupIdRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroupName.ValueEquals(other.ActionGroupName)
            && Description.ValueEquals(other.Description)
            && ParentActionGroupSignature.ValueEquals(other.ParentActionGroupSignature)
            && ParentActionGroupSignatureParams.ValueEquals(other.ParentActionGroupSignatureParams)
            && ActionGroupExecutor.ValueEquals(other.ActionGroupExecutor)
            && ActionGroupState.ValueEquals(other.ActionGroupState)
            && ApiSchema.ValueEquals(other.ApiSchema)
            && FunctionSchema.ValueEquals(other.FunctionSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroupName);
        hash.AddValue(Description);
        hash.AddValue(ParentActionGroupSignature);
        hash.AddValue(ParentActionGroupSignatureParams);
        hash.AddValue(ActionGroupExecutor);
        hash.AddValue(ActionGroupState);
        hash.AddValue(ApiSchema);
        hash.AddValue(FunctionSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
