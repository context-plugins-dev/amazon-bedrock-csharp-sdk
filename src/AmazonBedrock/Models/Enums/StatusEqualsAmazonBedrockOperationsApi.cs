using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusEqualsAmazonBedrockOperationsApi>))]
public sealed class StatusEqualsAmazonBedrockOperationsApi : OpenStringEnum<StatusEqualsAmazonBedrockOperationsApi>
{
    private StatusEqualsAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusEqualsAmazonBedrockOperationsApi Submitted = new("Submitted");

    public static readonly StatusEqualsAmazonBedrockOperationsApi InProgress = new("InProgress");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Completed = new("Completed");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Failed = new("Failed");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Stopping = new("Stopping");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Stopped = new("Stopped");

    public static readonly StatusEqualsAmazonBedrockOperationsApi PartiallyCompleted = new("PartiallyCompleted");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Expired = new("Expired");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Validating = new("Validating");

    public static readonly StatusEqualsAmazonBedrockOperationsApi Scheduled = new("Scheduled");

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
