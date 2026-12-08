using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FunctionResult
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
    /// Contains the user confirmation information about the function that was called.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationState")]
    public ConfirmationStateFunctionResult? ConfirmationState { get; init; }

    /// <summary>
    /// The name of the function that was called.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("function")]
    public string? Function { get; init; }

    /// <summary>
    /// The response from the function call using the parameters. The response might be returned directly or from the Lambda function. Specify TEXT or IMAGES. The key of the object is the content type. You can only specify one type. If you specify IMAGES, you can specify only one image. You can specify images only when the function in the returnControlInvocationResults is a computer use action. For more information, see Configure an Amazon Bedrock Agent to complete tasks with computer use tools.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseBody")]
    public IReadOnlyDictionary<string, ContentBody>? ResponseBody
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Controls the final response state returned to end user when API/Function execution failed. When this state is FAILURE, the request would fail with dependency failure exception. When this state is REPROMPT, the API/function response will be sent to model for re-prompt
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseState")]
    public ResponseState? ResponseState { get; init; }

    /// <summary>
    /// The agent's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FunctionResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionGroup.ValueEquals(other.ActionGroup)
            && ConfirmationState.ValueEquals(other.ConfirmationState)
            && Function.ValueEquals(other.Function)
            && ResponseBody.ValueEquals(other.ResponseBody)
            && ResponseState.ValueEquals(other.ResponseState)
            && AgentId.ValueEquals(other.AgentId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionGroup);
        hash.AddValue(ConfirmationState);
        hash.AddValue(Function);
        hash.AddValue(ResponseBody);
        hash.AddValue(ResponseState);
        hash.AddValue(AgentId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
