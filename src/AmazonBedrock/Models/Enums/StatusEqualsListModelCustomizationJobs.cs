using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusEqualsListModelCustomizationJobs>))]
public sealed class StatusEqualsListModelCustomizationJobs : OpenStringEnum<StatusEqualsListModelCustomizationJobs>
{
    private StatusEqualsListModelCustomizationJobs(string value) : base(value)
    {
    }

    public static readonly StatusEqualsListModelCustomizationJobs InProgress = new("InProgress");

    public static readonly StatusEqualsListModelCustomizationJobs Completed = new("Completed");

    public static readonly StatusEqualsListModelCustomizationJobs Failed = new("Failed");

    public static readonly StatusEqualsListModelCustomizationJobs Stopping = new("Stopping");

    public static readonly StatusEqualsListModelCustomizationJobs Stopped = new("Stopped");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
