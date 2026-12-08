using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Contains information about the function to invoke,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionInvocationTypeFunctionInvocationInput>))]
public sealed class ActionInvocationTypeFunctionInvocationInput : OpenStringEnum<ActionInvocationTypeFunctionInvocationInput>
{
    private ActionInvocationTypeFunctionInvocationInput(string value) : base(value)
    {
    }

    public static readonly ActionInvocationTypeFunctionInvocationInput Result = new("RESULT");

    public static readonly ActionInvocationTypeFunctionInvocationInput UserConfirmation = new("USER_CONFIRMATION");

    public static readonly ActionInvocationTypeFunctionInvocationInput UserConfirmationAndResult = new(
        "USER_CONFIRMATION_AND_RESULT");

    public TResult Match<TResult>(Func<TResult> onResult,
        Func<TResult> onUserConfirmation,
        Func<TResult> onUserConfirmationAndResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Result => onResult(),
            _ when this == UserConfirmation => onUserConfirmation(),
            _ when this == UserConfirmationAndResult => onUserConfirmationAndResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onResult,
        Action onUserConfirmation,
        Action onUserConfirmationAndResult,
        Action<string> otherwise)
    {
        if (this == Result) onResult();
        else if (this == UserConfirmation) onUserConfirmation();
        else if (this == UserConfirmationAndResult) onUserConfirmationAndResult();
        else otherwise(Value);
    }
}
