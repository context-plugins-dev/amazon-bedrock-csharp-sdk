using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Contains the user confirmation information about the function that was called.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfirmationStateFunctionResult>))]
public sealed class ConfirmationStateFunctionResult : OpenStringEnum<ConfirmationStateFunctionResult>
{
    private ConfirmationStateFunctionResult(string value) : base(value)
    {
    }

    public static readonly ConfirmationStateFunctionResult Confirm = new("CONFIRM");

    public static readonly ConfirmationStateFunctionResult Deny = new("DENY");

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
