using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the job. A successful job transitions from in-progress to completed when the imported model is ready to use. If the job failed, the failure message contains information about why the job failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockModelImportJobsApi>))]
public sealed class StatusAmazonBedrockModelImportJobsApi : OpenStringEnum<StatusAmazonBedrockModelImportJobsApi>
{
    private StatusAmazonBedrockModelImportJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockModelImportJobsApi InProgress = new("InProgress");

    public static readonly StatusAmazonBedrockModelImportJobsApi Completed = new("Completed");

    public static readonly StatusAmazonBedrockModelImportJobsApi Failed = new("Failed");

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
