using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsAgentversionsActiongroupsRequest
{
    /// <summary>
    /// The name to give the action group.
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
    /// A description of the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specify a built-in or computer use action for this action group. If you specify a value, you must leave the description, apiSchema, and actionGroupExecutor fields empty for this action group. To allow your agent to request the user for additional information when trying to complete a task, set this field to AMAZON.UserInput. To allow your agent to generate, run, and troubleshoot code when trying to complete a task, set this field to AMAZON.CodeInterpreter. To allow your agent to use an Anthropic computer use tool, specify one of the following values. Computer use is a new Anthropic Claude mode
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentActionGroupSignature")]
    public ParentActionGroupSignature? ParentActionGroupSignature { get; init; }

    /// <summary>
    /// The configuration settings for a computer use action. Computer use is a new Anthropic Claude model capability (in beta) available with Anthropic Claude 3.7 Sonnet and Claude 3.5 Sonnet v2 only. For more information, see Configure an Amazon Bedrock Agent to complete tasks with computer use tools.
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
    /// Specifies whether the action group is available for the agent to invoke or not when sending an InvokeAgent request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupState")]
    public ActionGroupState? ActionGroupState { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionSchema")]
    public FunctionSchema? FunctionSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsAgentversionsActiongroupsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroupName.ValueEquals(other.ActionGroupName)
            && ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && ParentActionGroupSignature.ValueEquals(other.ParentActionGroupSignature)
            && ParentActionGroupSignatureParams.ValueEquals(other.ParentActionGroupSignatureParams)
            && ActionGroupExecutor.ValueEquals(other.ActionGroupExecutor)
            && ApiSchema.ValueEquals(other.ApiSchema)
            && ActionGroupState.ValueEquals(other.ActionGroupState)
            && FunctionSchema.ValueEquals(other.FunctionSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroupName);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(ParentActionGroupSignature);
        hash.AddValue(ParentActionGroupSignatureParams);
        hash.AddValue(ActionGroupExecutor);
        hash.AddValue(ApiSchema);
        hash.AddValue(ActionGroupState);
        hash.AddValue(FunctionSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
