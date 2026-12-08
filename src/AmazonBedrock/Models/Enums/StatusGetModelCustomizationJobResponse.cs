using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the job. A successful job transitions from in-progress to completed when the output model is ready to use. If the job failed, the failure message contains information about why the job failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetModelCustomizationJobResponse>))]
public sealed class StatusGetModelCustomizationJobResponse : OpenStringEnum<StatusGetModelCustomizationJobResponse>
{
    private StatusGetModelCustomizationJobResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetModelCustomizationJobResponse InProgress = new("InProgress");

    public static readonly StatusGetModelCustomizationJobResponse Completed = new("Completed");

    public static readonly StatusGetModelCustomizationJobResponse Failed = new("Failed");

    public static readonly StatusGetModelCustomizationJobResponse Stopping = new("Stopping");

    public static readonly StatusGetModelCustomizationJobResponse Stopped = new("Stopped");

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
