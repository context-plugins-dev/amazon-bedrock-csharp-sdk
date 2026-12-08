using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The overall status of the test run (e.g., COMPLETED, FAILED, IN_PROGRESS).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestRunStatus>))]
public sealed class TestRunStatus : OpenStringEnum<TestRunStatus>
{
    private TestRunStatus(string value) : base(value)
    {
    }

    public static readonly TestRunStatus NotStarted = new("NOT_STARTED");

    public static readonly TestRunStatus Scheduled = new("SCHEDULED");

    public static readonly TestRunStatus InProgress = new("IN_PROGRESS");

    public static readonly TestRunStatus Completed = new("COMPLETED");

    public static readonly TestRunStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onScheduled,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == Scheduled => onScheduled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onScheduled,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == Scheduled) onScheduled();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
