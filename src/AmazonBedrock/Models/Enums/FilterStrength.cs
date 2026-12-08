using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The filter strength setting for the guardrail content filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterStrength>))]
public sealed class FilterStrength : OpenStringEnum<FilterStrength>
{
    private FilterStrength(string value) : base(value)
    {
    }

    public static readonly FilterStrength None = new("NONE");

    public static readonly FilterStrength Low = new("LOW");

    public static readonly FilterStrength Medium = new("MEDIUM");

    public static readonly FilterStrength High = new("HIGH");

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
