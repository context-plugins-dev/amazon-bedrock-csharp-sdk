using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ApiResultModel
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
    /// The HTTP method for the API operation.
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
    /// Controls the API operations or functions to invoke based on the user confirmation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationState")]
    public ConfirmationState? ConfirmationState { get; init; }

    /// <summary>
    /// Controls the final response state returned to end user when API/Function execution failed. When this state is FAILURE, the request would fail with dependency failure exception. When this state is REPROMPT, the API/function response will be sent to model for re-prompt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseState")]
    public ResponseState? ResponseState { get; init; }

    /// <summary>
    /// http status code from API execution response (for example: 200, 400, 500).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpStatusCode")]
    public int? HttpStatusCode { get; init; }

    /// <summary>
    /// The response body from the API operation. The key of the object is the content type (currently, only TEXT is supported). The response may be returned directly or from the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseBody")]
    public IReadOnlyDictionary<string, ContentBody>? ResponseBody
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The agent's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiResultModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroup.ValueEquals(other.ActionGroup)
            && HttpMethod.ValueEquals(other.HttpMethod)
            && ApiPath.ValueEquals(other.ApiPath)
            && ConfirmationState.ValueEquals(other.ConfirmationState)
            && ResponseState.ValueEquals(other.ResponseState)
            && HttpStatusCode.ValueEquals(other.HttpStatusCode)
            && ResponseBody.ValueEquals(other.ResponseBody)
            && AgentId.ValueEquals(other.AgentId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroup);
        hash.AddValue(HttpMethod);
        hash.AddValue(ApiPath);
        hash.AddValue(ConfirmationState);
        hash.AddValue(ResponseState);
        hash.AddValue(HttpStatusCode);
        hash.AddValue(ResponseBody);
        hash.AddValue(AgentId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
