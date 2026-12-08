using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the tool execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSuccess>))]
public sealed class StatusSuccess : OpenStringEnum<StatusSuccess>
{
    private StatusSuccess(string value) : base(value)
    {
    }

    public static readonly StatusSuccess Success = new("success");

    public static readonly StatusSuccess Error = new("error");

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
