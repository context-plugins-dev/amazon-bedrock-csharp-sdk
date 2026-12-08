using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether a model version is available (ACTIVE) or deprecated (LEGACY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockFoundationModelsApi>))]
public sealed class StatusAmazonBedrockFoundationModelsApi : OpenStringEnum<StatusAmazonBedrockFoundationModelsApi>
{
    private StatusAmazonBedrockFoundationModelsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockFoundationModelsApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockFoundationModelsApi Legacy = new("LEGACY");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onLegacy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Legacy => onLegacy(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onLegacy, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Legacy) onLegacy();
        else otherwise(Value);
    }
}
