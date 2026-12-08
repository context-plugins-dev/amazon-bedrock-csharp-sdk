using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the batch evaluation after the stop request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStopBatchEvaluationResponse>))]
public sealed class StatusStopBatchEvaluationResponse : OpenStringEnum<StatusStopBatchEvaluationResponse>
{
    private StatusStopBatchEvaluationResponse(string value) : base(value)
    {
    }

    public static readonly StatusStopBatchEvaluationResponse Pending = new("PENDING");

    public static readonly StatusStopBatchEvaluationResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusStopBatchEvaluationResponse Completed = new("COMPLETED");

    public static readonly StatusStopBatchEvaluationResponse CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly StatusStopBatchEvaluationResponse Failed = new("FAILED");

    public static readonly StatusStopBatchEvaluationResponse Stopping = new("STOPPING");

    public static readonly StatusStopBatchEvaluationResponse Stopped = new("STOPPED");

    public static readonly StatusStopBatchEvaluationResponse Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
