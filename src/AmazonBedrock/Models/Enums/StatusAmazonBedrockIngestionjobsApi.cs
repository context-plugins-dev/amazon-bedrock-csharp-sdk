using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the data ingestion job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockIngestionjobsApi>))]
public sealed class StatusAmazonBedrockIngestionjobsApi : OpenStringEnum<StatusAmazonBedrockIngestionjobsApi>
{
    private StatusAmazonBedrockIngestionjobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockIngestionjobsApi Starting = new("STARTING");

    public static readonly StatusAmazonBedrockIngestionjobsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonBedrockIngestionjobsApi Complete = new("COMPLETE");

    public static readonly StatusAmazonBedrockIngestionjobsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockIngestionjobsApi Stopping = new("STOPPING");

    public static readonly StatusAmazonBedrockIngestionjobsApi Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting,
        Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
