using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The truncation strategy to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strategy>))]
public sealed class Strategy : OpenStringEnum<Strategy>
{
    private Strategy(string value) : base(value)
    {
    }

    public static readonly Strategy SlidingWindow = new("sliding_window");

    public static readonly Strategy Summarization = new("summarization");

    public static readonly Strategy None = new("none");

    public TResult Match<TResult>(Func<TResult> onSlidingWindow,
        Func<TResult> onSummarization,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SlidingWindow => onSlidingWindow(),
            _ when this == Summarization => onSummarization(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlidingWindow, Action onSummarization, Action onNone, Action<string> otherwise)
    {
        if (this == SlidingWindow) onSlidingWindow();
        else if (this == Summarization) onSummarization();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
