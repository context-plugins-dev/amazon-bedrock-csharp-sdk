using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the deleted job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusBatchDeleteAdvancedPromptOptimizationJobItem>))]
public sealed class JobStatusBatchDeleteAdvancedPromptOptimizationJobItem : OpenStringEnum<JobStatusBatchDeleteAdvancedPromptOptimizationJobItem>
{
    private JobStatusBatchDeleteAdvancedPromptOptimizationJobItem(string value) : base(value)
    {
    }

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem InProgress = new("InProgress");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem Completed = new("Completed");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem Failed = new("Failed");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem PartiallyCompleted = new(
        "PartiallyCompleted");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem Stopping = new("Stopping");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem Stopped = new("Stopped");

    public static readonly JobStatusBatchDeleteAdvancedPromptOptimizationJobItem Deleting = new("Deleting");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onPartiallyCompleted,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == PartiallyCompleted => onPartiallyCompleted(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onPartiallyCompleted,
        Action onStopping,
        Action onStopped,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == PartiallyCompleted) onPartiallyCompleted();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
