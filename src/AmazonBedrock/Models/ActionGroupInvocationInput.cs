using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ActionGroupInvocationInput
{
    /// <summary>
    /// The name of the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupName")]
    public string? ActionGroupName { get; init; }

    /// <summary>
    /// The API method being used, based off the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verb")]
    public string? Verb { get; init; }

    /// <summary>
    /// The path to the API to call, based off the action group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiPath")]
    public string? ApiPath { get; init; }

    /// <summary>
    /// The parameters in the Lambda input event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestBody")]
    public RequestBody? RequestBody { get; init; }

    /// <summary>
    /// The function in the action group to call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("function")]
    public string? Function { get; init; }

    /// <summary>
    /// How fulfillment of the action is handled. For more information, see Handling fulfillment of the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionType")]
    public ExecutionType? ExecutionType { get; init; }

    /// <summary>
    /// The unique identifier of the invocation. Only returned if the executionType is RETURN_CONTROL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationId")]
    public string? InvocationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionGroupInvocationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroupName.ValueEquals(other.ActionGroupName)
            && Verb.ValueEquals(other.Verb)
            && ApiPath.ValueEquals(other.ApiPath)
            && Parameters.ValueEquals(other.Parameters)
            && RequestBody.ValueEquals(other.RequestBody)
            && Function.ValueEquals(other.Function)
            && ExecutionType.ValueEquals(other.ExecutionType)
            && InvocationId.ValueEquals(other.InvocationId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroupName);
        hash.AddValue(Verb);
        hash.AddValue(ApiPath);
        hash.AddValue(Parameters);
        hash.AddValue(RequestBody);
        hash.AddValue(Function);
        hash.AddValue(ExecutionType);
        hash.AddValue(InvocationId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
