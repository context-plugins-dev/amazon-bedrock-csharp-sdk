using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The execution status indicating whether the A/B test is currently running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatusVariantGhrmej>))]
public sealed class ExecutionStatusVariantGhrmej : OpenStringEnum<ExecutionStatusVariantGhrmej>
{
    private ExecutionStatusVariantGhrmej(string value) : base(value)
    {
    }

    public static readonly ExecutionStatusVariantGhrmej Paused = new("PAUSED");

    public static readonly ExecutionStatusVariantGhrmej Running = new("RUNNING");

    public static readonly ExecutionStatusVariantGhrmej Stopped = new("STOPPED");

    public static readonly ExecutionStatusVariantGhrmej NotStarted = new("NOT_STARTED");

    public TResult Match<TResult>(Func<TResult> onPaused,
        Func<TResult> onRunning,
        Func<TResult> onStopped,
        Func<TResult> onNotStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paused => onPaused(),
            _ when this == Running => onRunning(),
            _ when this == Stopped => onStopped(),
            _ when this == NotStarted => onNotStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaused,
        Action onRunning,
        Action onStopped,
        Action onNotStarted,
        Action<string> otherwise)
    {
        if (this == Paused) onPaused();
        else if (this == Running) onRunning();
        else if (this == Stopped) onStopped();
        else if (this == NotStarted) onNotStarted();
        else otherwise(Value);
    }
}
