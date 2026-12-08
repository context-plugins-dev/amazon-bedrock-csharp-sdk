using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the evaluation job for deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusAmazonBedrockEvaluationJobsApi>))]
public sealed class JobStatusAmazonBedrockEvaluationJobsApi : OpenStringEnum<JobStatusAmazonBedrockEvaluationJobsApi>
{
    private JobStatusAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi InProgress = new("InProgress");

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi Completed = new("Completed");

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi Failed = new("Failed");

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi Stopping = new("Stopping");

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi Stopped = new("Stopped");

    public static readonly JobStatusAmazonBedrockEvaluationJobsApi Deleting = new("Deleting");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
