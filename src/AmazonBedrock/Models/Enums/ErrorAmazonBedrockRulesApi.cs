using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ErrorAmazonBedrockRulesApi>))]
public sealed class ErrorAmazonBedrockRulesApi : OpenStringEnum<ErrorAmazonBedrockRulesApi>
{
    private ErrorAmazonBedrockRulesApi(string value) : base(value)
    {
    }

    public static readonly ErrorAmazonBedrockRulesApi ConnectionError = new("CONNECTION_ERROR");

    public static readonly ErrorAmazonBedrockRulesApi FirstByteTimeout = new("FIRST_BYTE_TIMEOUT");

    public static readonly ErrorAmazonBedrockRulesApi Unroutable = new("UNROUTABLE");

    public TResult Match<TResult>(Func<TResult> onConnectionError,
        Func<TResult> onFirstByteTimeout,
        Func<TResult> onUnroutable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConnectionError => onConnectionError(),
            _ when this == FirstByteTimeout => onFirstByteTimeout(),
            _ when this == Unroutable => onUnroutable(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnectionError,
        Action onFirstByteTimeout,
        Action onUnroutable,
        Action<string> otherwise)
    {
        if (this == ConnectionError) onConnectionError();
        else if (this == FirstByteTimeout) onFirstByteTimeout();
        else if (this == Unroutable) onUnroutable();
        else otherwise(Value);
    }
}
