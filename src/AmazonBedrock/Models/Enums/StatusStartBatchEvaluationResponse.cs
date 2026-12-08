using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the batch evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStartBatchEvaluationResponse>))]
public sealed class StatusStartBatchEvaluationResponse : OpenStringEnum<StatusStartBatchEvaluationResponse>
{
    private StatusStartBatchEvaluationResponse(string value) : base(value)
    {
    }

    public static readonly StatusStartBatchEvaluationResponse Pending = new("PENDING");

    public static readonly StatusStartBatchEvaluationResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusStartBatchEvaluationResponse Completed = new("COMPLETED");

    public static readonly StatusStartBatchEvaluationResponse CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly StatusStartBatchEvaluationResponse Failed = new("FAILED");

    public static readonly StatusStartBatchEvaluationResponse Stopping = new("STOPPING");

    public static readonly StatusStartBatchEvaluationResponse Stopped = new("STOPPED");

    public static readonly StatusStartBatchEvaluationResponse Deleting = new("DELETING");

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
