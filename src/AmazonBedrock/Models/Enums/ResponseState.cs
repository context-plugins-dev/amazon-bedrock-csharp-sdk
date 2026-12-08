using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Controls the final response state returned to end user when API/Function execution failed. When this state is FAILURE, the request would fail with dependency failure exception. When this state is REPROMPT, the API/function response will be sent to model for re-prompt
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResponseState>))]
public sealed class ResponseState : OpenStringEnum<ResponseState>
{
    private ResponseState(string value) : base(value)
    {
    }

    public static readonly ResponseState Failure = new("FAILURE");

    public static readonly ResponseState Reprompt = new("REPROMPT");

    public TResult Match<TResult>(Func<TResult> onFailure, Func<TResult> onReprompt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failure => onFailure(),
            _ when this == Reprompt => onReprompt(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailure, Action onReprompt, Action<string> otherwise)
    {
        if (this == Failure) onFailure();
        else if (this == Reprompt) onReprompt();
        else otherwise(Value);
    }
}
