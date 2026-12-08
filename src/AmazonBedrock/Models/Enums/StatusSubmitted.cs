using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the batch inference job. The following statuses are possible: Submitted – This job has been submitted to a queue for validation. Validating – This job is being validated for the requirements described in Format and upload your batch inference data. The criteria include the following: Your IAM service role has access to the Amazon S3 buckets containing your files. Your files are .jsonl files and each individual record is a JSON object in the correct format. Note that validation doesn't check if the modelInput value matches the request body for the model. Your files fulfill the req
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSubmitted>))]
public sealed class StatusSubmitted : OpenStringEnum<StatusSubmitted>
{
    private StatusSubmitted(string value) : base(value)
    {
    }

    public static readonly StatusSubmitted Submitted = new("Submitted");

    public static readonly StatusSubmitted InProgress = new("InProgress");

    public static readonly StatusSubmitted Completed = new("Completed");

    public static readonly StatusSubmitted Failed = new("Failed");

    public static readonly StatusSubmitted Stopping = new("Stopping");

    public static readonly StatusSubmitted Stopped = new("Stopped");

    public static readonly StatusSubmitted PartiallyCompleted = new("PartiallyCompleted");

    public static readonly StatusSubmitted Expired = new("Expired");

    public static readonly StatusSubmitted Validating = new("Validating");

    public static readonly StatusSubmitted Scheduled = new("Scheduled");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onPartiallyCompleted,
        Func<TResult> onExpired,
        Func<TResult> onValidating,
        Func<TResult> onScheduled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == PartiallyCompleted => onPartiallyCompleted(),
            _ when this == Expired => onExpired(),
            _ when this == Validating => onValidating(),
            _ when this == Scheduled => onScheduled(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action onPartiallyCompleted,
        Action onExpired,
        Action onValidating,
        Action onScheduled,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == PartiallyCompleted) onPartiallyCompleted();
        else if (this == Expired) onExpired();
        else if (this == Validating) onValidating();
        else if (this == Scheduled) onScheduled();
        else otherwise(Value);
    }
}
