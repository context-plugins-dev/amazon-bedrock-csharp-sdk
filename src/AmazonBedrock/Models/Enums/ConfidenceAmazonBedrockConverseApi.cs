using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The guardrail confidence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfidenceAmazonBedrockConverseApi>))]
public sealed class ConfidenceAmazonBedrockConverseApi : OpenStringEnum<ConfidenceAmazonBedrockConverseApi>
{
    private ConfidenceAmazonBedrockConverseApi(string value) : base(value)
    {
    }

    public static readonly ConfidenceAmazonBedrockConverseApi None = new("NONE");

    public static readonly ConfidenceAmazonBedrockConverseApi Low = new("LOW");

    public static readonly ConfidenceAmazonBedrockConverseApi Medium = new("MEDIUM");

    public static readonly ConfidenceAmazonBedrockConverseApi High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
