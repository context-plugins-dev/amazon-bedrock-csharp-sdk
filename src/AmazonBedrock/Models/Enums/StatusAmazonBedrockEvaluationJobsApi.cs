using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the evaluation job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockEvaluationJobsApi>))]
public sealed class StatusAmazonBedrockEvaluationJobsApi : OpenStringEnum<StatusAmazonBedrockEvaluationJobsApi>
{
    private StatusAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockEvaluationJobsApi InProgress = new("InProgress");

    public static readonly StatusAmazonBedrockEvaluationJobsApi Completed = new("Completed");

    public static readonly StatusAmazonBedrockEvaluationJobsApi Failed = new("Failed");

    public static readonly StatusAmazonBedrockEvaluationJobsApi Stopping = new("Stopping");

    public static readonly StatusAmazonBedrockEvaluationJobsApi Stopped = new("Stopped");

    public static readonly StatusAmazonBedrockEvaluationJobsApi Deleting = new("Deleting");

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
