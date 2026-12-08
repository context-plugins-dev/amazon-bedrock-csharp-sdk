using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The time period for the rate limit. Valid values: second—Measures the rate limit over a one-second window. minute—Measures the rate limit over a one-minute window.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Period>))]
public sealed class Period : OpenStringEnum<Period>
{
    private Period(string value) : base(value)
    {
    }

    public static readonly Period Second = new("second");

    public static readonly Period Minute = new("minute");

    public TResult Match<TResult>(Func<TResult> onSecond, Func<TResult> onMinute, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Second => onSecond(),
            _ when this == Minute => onMinute(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecond, Action onMinute, Action<string> otherwise)
    {
        if (this == Second) onSecond();
        else if (this == Minute) onMinute();
        else otherwise(Value);
    }
}
