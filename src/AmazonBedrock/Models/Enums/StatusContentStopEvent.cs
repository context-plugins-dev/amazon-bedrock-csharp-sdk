using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The final status of the command execution. Valid values are COMPLETED for successful completion or TIMED_OUT if the command exceeded the specified timeout.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContentStopEvent>))]
public sealed class StatusContentStopEvent : OpenStringEnum<StatusContentStopEvent>
{
    private StatusContentStopEvent(string value) : base(value)
    {
    }

    public static readonly StatusContentStopEvent Completed = new("COMPLETED");

    public static readonly StatusContentStopEvent TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onTimedOut, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
