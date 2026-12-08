using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The strength of the content filter to apply to prompts. As you increase the filter strength, the likelihood of filtering harmful content increases and the probability of seeing harmful content in your application reduces.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputStrength>))]
public sealed class InputStrength : OpenStringEnum<InputStrength>
{
    private InputStrength(string value) : base(value)
    {
    }

    public static readonly InputStrength None = new("NONE");

    public static readonly InputStrength Low = new("LOW");

    public static readonly InputStrength Medium = new("MEDIUM");

    public static readonly InputStrength High = new("HIGH");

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
