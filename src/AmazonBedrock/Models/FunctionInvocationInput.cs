using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FunctionInvocationInput
{
    /// <summary>
    /// The action group that the function belongs to.
    /// </summary>
    [JsonPropertyName("actionGroup")]
    public required string ActionGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of parameters of the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<FunctionParameter>? Parameters { get; init; }

    /// <summary>
    /// The name of the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("function")]
    public string? Function { get; init; }

    /// <summary>
    /// Contains information about the function to invoke,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionInvocationType")]
    public ActionInvocationTypeFunctionInvocationInput? ActionInvocationType { get; init; }

    /// <summary>
    /// The agent's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    /// <summary>
    /// The collaborator's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorName")]
    public string? CollaboratorName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FunctionInvocationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroup.ValueEquals(other.ActionGroup)
            && Parameters.ValueEquals(other.Parameters)
            && Function.ValueEquals(other.Function)
            && ActionInvocationType.ValueEquals(other.ActionInvocationType)
            && AgentId.ValueEquals(other.AgentId)
            && CollaboratorName.ValueEquals(other.CollaboratorName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroup);
        hash.AddValue(Parameters);
        hash.AddValue(Function);
        hash.AddValue(ActionInvocationType);
        hash.AddValue(AgentId);
        hash.AddValue(CollaboratorName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
