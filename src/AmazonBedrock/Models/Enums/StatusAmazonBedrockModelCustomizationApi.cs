using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the custom model deployment. Possible values are CREATING, ACTIVE, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockModelCustomizationApi>))]
public sealed class StatusAmazonBedrockModelCustomizationApi : OpenStringEnum<StatusAmazonBedrockModelCustomizationApi>
{
    private StatusAmazonBedrockModelCustomizationApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockModelCustomizationApi Creating = new("Creating");

    public static readonly StatusAmazonBedrockModelCustomizationApi Active = new("Active");

    public static readonly StatusAmazonBedrockModelCustomizationApi Failed = new("Failed");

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
