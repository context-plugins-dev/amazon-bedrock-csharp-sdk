using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the DataAutomationLibraryIngestionJob
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusAmazonBedrockLibraryIngestionJobsApi>))]
public sealed class JobStatusAmazonBedrockLibraryIngestionJobsApi : OpenStringEnum<JobStatusAmazonBedrockLibraryIngestionJobsApi>
{
    private JobStatusAmazonBedrockLibraryIngestionJobsApi(string value) : base(value)
    {
    }

    public static readonly JobStatusAmazonBedrockLibraryIngestionJobsApi InProgress = new("IN_PROGRESS");

    public static readonly JobStatusAmazonBedrockLibraryIngestionJobsApi Completed = new("COMPLETED");

    public static readonly JobStatusAmazonBedrockLibraryIngestionJobsApi CompletedWithErrors = new(
        "COMPLETED_WITH_ERRORS");

    public static readonly JobStatusAmazonBedrockLibraryIngestionJobsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
