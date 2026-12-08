using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the model copy job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockModelCopyJobsApi>))]
public sealed class StatusAmazonBedrockModelCopyJobsApi : OpenStringEnum<StatusAmazonBedrockModelCopyJobsApi>
{
    private StatusAmazonBedrockModelCopyJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockModelCopyJobsApi InProgress = new("InProgress");

    public static readonly StatusAmazonBedrockModelCopyJobsApi Completed = new("Completed");

    public static readonly StatusAmazonBedrockModelCopyJobsApi Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
