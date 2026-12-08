using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the tool result block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusToolResultBlockStart>))]
public sealed class StatusToolResultBlockStart : OpenStringEnum<StatusToolResultBlockStart>
{
    private StatusToolResultBlockStart(string value) : base(value)
    {
    }

    public static readonly StatusToolResultBlockStart Success = new("success");

    public static readonly StatusToolResultBlockStart Error = new("error");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
