using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the validation sub-task of the job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusValidationDetails>))]
public sealed class StatusValidationDetails : OpenStringEnum<StatusValidationDetails>
{
    private StatusValidationDetails(string value) : base(value)
    {
    }

    public static readonly StatusValidationDetails InProgress = new("InProgress");

    public static readonly StatusValidationDetails Completed = new("Completed");

    public static readonly StatusValidationDetails Stopping = new("Stopping");

    public static readonly StatusValidationDetails Stopped = new("Stopped");

    public static readonly StatusValidationDetails Failed = new("Failed");

    public static readonly StatusValidationDetails NotStarted = new("NotStarted");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onFailed,
        Func<TResult> onNotStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Failed => onFailed(),
            _ when this == NotStarted => onNotStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onStopping,
        Action onStopped,
        Action onFailed,
        Action onNotStarted,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Failed) onFailed();
        else if (this == NotStarted) onNotStarted();
        else otherwise(Value);
    }
}
