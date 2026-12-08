using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Level of reasoning effort applied during RFT training. Higher values may improve response quality but increase training time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasoningEffort>))]
public sealed class ReasoningEffort : OpenStringEnum<ReasoningEffort>
{
    private ReasoningEffort(string value) : base(value)
    {
    }

    public static readonly ReasoningEffort Low = new("low");

    public static readonly ReasoningEffort Medium = new("medium");

    public static readonly ReasoningEffort High = new("high");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
