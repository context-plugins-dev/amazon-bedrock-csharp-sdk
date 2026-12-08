using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status for the tool result content block. This field is only supported by Amazon Nova and Anthropic Claude 3 and 4 models.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusToolResultBlock>))]
public sealed class StatusToolResultBlock : OpenStringEnum<StatusToolResultBlock>
{
    private StatusToolResultBlock(string value) : base(value)
    {
    }

    public static readonly StatusToolResultBlock Success = new("success");

    public static readonly StatusToolResultBlock Error = new("error");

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
