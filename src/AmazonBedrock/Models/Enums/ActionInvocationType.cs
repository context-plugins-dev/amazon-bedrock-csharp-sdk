using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Contains information about the API operation to invoke.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionInvocationType>))]
public sealed class ActionInvocationType : OpenStringEnum<ActionInvocationType>
{
    private ActionInvocationType(string value) : base(value)
    {
    }

    public static readonly ActionInvocationType Result = new("RESULT");

    public static readonly ActionInvocationType UserConfirmation = new("USER_CONFIRMATION");

    public static readonly ActionInvocationType UserConfirmationAndResult = new("USER_CONFIRMATION_AND_RESULT");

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
