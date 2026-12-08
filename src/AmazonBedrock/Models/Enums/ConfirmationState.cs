using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Controls the API operations or functions to invoke based on the user confirmation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfirmationState>))]
public sealed class ConfirmationState : OpenStringEnum<ConfirmationState>
{
    private ConfirmationState(string value) : base(value)
    {
    }

    public static readonly ConfirmationState Confirm = new("CONFIRM");

    public static readonly ConfirmationState Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onConfirm, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Confirm => onConfirm(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirm, Action onDeny, Action<string> otherwise)
    {
        if (this == Confirm) onConfirm();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
