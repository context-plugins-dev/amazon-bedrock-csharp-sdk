using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeAgentActionGroup
{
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
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupExecutor")]
    public BedrockAgentRuntimeActionGroupExecutor? ActionGroupExecutor { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiSchema")]
    public BedrockAgentRuntimeApiSchema? ApiSchema { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionSchema")]
    public BedrockAgentRuntimeFunctionSchema? FunctionSchema { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeAgentActionGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroupName.ValueEquals(other.ActionGroupName)
            && Description.ValueEquals(other.Description)
            && ParentActionGroupSignature.ValueEquals(other.ParentActionGroupSignature)
            && ActionGroupExecutor.ValueEquals(other.ActionGroupExecutor)
            && ApiSchema.ValueEquals(other.ApiSchema)
            && FunctionSchema.ValueEquals(other.FunctionSchema)
            && ParentActionGroupSignatureParams.ValueEquals(other.ParentActionGroupSignatureParams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroupName);
        hash.AddValue(Description);
        hash.AddValue(ParentActionGroupSignature);
        hash.AddValue(ActionGroupExecutor);
        hash.AddValue(ApiSchema);
        hash.AddValue(FunctionSchema);
        hash.AddValue(ParentActionGroupSignatureParams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
