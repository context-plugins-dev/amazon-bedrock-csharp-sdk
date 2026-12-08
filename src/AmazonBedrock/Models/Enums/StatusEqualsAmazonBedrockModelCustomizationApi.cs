using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusEqualsAmazonBedrockModelCustomizationApi>))]
public sealed class StatusEqualsAmazonBedrockModelCustomizationApi : OpenStringEnum<StatusEqualsAmazonBedrockModelCustomizationApi>
{
    private StatusEqualsAmazonBedrockModelCustomizationApi(string value) : base(value)
    {
    }

    public static readonly StatusEqualsAmazonBedrockModelCustomizationApi Creating = new("Creating");

    public static readonly StatusEqualsAmazonBedrockModelCustomizationApi Active = new("Active");

    public static readonly StatusEqualsAmazonBedrockModelCustomizationApi Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
