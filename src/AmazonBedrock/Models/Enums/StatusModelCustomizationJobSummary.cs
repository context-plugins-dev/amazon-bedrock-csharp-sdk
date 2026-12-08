using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Status of the customization job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusModelCustomizationJobSummary>))]
public sealed class StatusModelCustomizationJobSummary : OpenStringEnum<StatusModelCustomizationJobSummary>
{
    private StatusModelCustomizationJobSummary(string value) : base(value)
    {
    }

    public static readonly StatusModelCustomizationJobSummary InProgress = new("InProgress");

    public static readonly StatusModelCustomizationJobSummary Completed = new("Completed");

    public static readonly StatusModelCustomizationJobSummary Failed = new("Failed");

    public static readonly StatusModelCustomizationJobSummary Stopping = new("Stopping");

    public static readonly StatusModelCustomizationJobSummary Stopped = new("Stopped");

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
