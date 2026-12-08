using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ApiInvocationInput
{
    /// <summary>
    /// The action group that the API operation belongs to.
    /// </summary>
    [JsonPropertyName("actionGroup")]
    public required string ActionGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP method of the API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpMethod")]
    public string? HttpMethod { get; init; }

    /// <summary>
    /// The path to the API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiPath")]
    public string? ApiPath { get; init; }

    /// <summary>
    /// The parameters to provide for the API request, as the agent elicited from the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<ApiParameter>? Parameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestBody")]
    public ApiRequestBody? RequestBody { get; init; }

    /// <summary>
    /// Contains information about the API operation to invoke.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionInvocationType")]
    public ActionInvocationType? ActionInvocationType { get; init; }

    /// <summary>
    /// The agent's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    /// <summary>
    /// The agent collaborator's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorName")]
    public string? CollaboratorName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiInvocationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroup.ValueEquals(other.ActionGroup)
            && HttpMethod.ValueEquals(other.HttpMethod)
            && ApiPath.ValueEquals(other.ApiPath)
            && Parameters.ValueEquals(other.Parameters)
            && RequestBody.ValueEquals(other.RequestBody)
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
        hash.AddValue(HttpMethod);
        hash.AddValue(ApiPath);
        hash.AddValue(Parameters);
        hash.AddValue(RequestBody);
        hash.AddValue(ActionInvocationType);
        hash.AddValue(AgentId);
        hash.AddValue(CollaboratorName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
