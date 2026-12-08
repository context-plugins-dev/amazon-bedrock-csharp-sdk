using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the action execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockSessionsApi>))]
public sealed class StatusAmazonBedrockSessionsApi : OpenStringEnum<StatusAmazonBedrockSessionsApi>
{
    private StatusAmazonBedrockSessionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockSessionsApi Success = new("SUCCESS");

    public static readonly StatusAmazonBedrockSessionsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailed, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
