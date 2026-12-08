using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The reason that the flow completed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompletionReason>))]
public sealed class CompletionReason : OpenStringEnum<CompletionReason>
{
    private CompletionReason(string value) : base(value)
    {
    }

    public static readonly CompletionReason Success = new("SUCCESS");

    public static readonly CompletionReason InputRequired = new("INPUT_REQUIRED");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onInputRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == InputRequired => onInputRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onInputRequired, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == InputRequired) onInputRequired();
        else otherwise(Value);
    }
}
