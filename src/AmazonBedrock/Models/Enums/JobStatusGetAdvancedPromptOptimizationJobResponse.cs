using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the advanced prompt optimization job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusGetAdvancedPromptOptimizationJobResponse>))]
public sealed class JobStatusGetAdvancedPromptOptimizationJobResponse : OpenStringEnum<JobStatusGetAdvancedPromptOptimizationJobResponse>
{
    private JobStatusGetAdvancedPromptOptimizationJobResponse(string value) : base(value)
    {
    }

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse InProgress = new("InProgress");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse Completed = new("Completed");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse Failed = new("Failed");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse PartiallyCompleted = new(
        "PartiallyCompleted");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse Stopping = new("Stopping");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse Stopped = new("Stopped");

    public static readonly JobStatusGetAdvancedPromptOptimizationJobResponse Deleting = new("Deleting");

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
