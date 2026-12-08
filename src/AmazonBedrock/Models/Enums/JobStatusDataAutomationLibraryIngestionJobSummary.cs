using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobStatusDataAutomationLibraryIngestionJobSummary>))]
public sealed class JobStatusDataAutomationLibraryIngestionJobSummary : OpenStringEnum<JobStatusDataAutomationLibraryIngestionJobSummary>
{
    private JobStatusDataAutomationLibraryIngestionJobSummary(string value) : base(value)
    {
    }

    public static readonly JobStatusDataAutomationLibraryIngestionJobSummary InProgress = new("IN_PROGRESS");

    public static readonly JobStatusDataAutomationLibraryIngestionJobSummary Completed = new("COMPLETED");

    public static readonly JobStatusDataAutomationLibraryIngestionJobSummary CompletedWithErrors = new(
        "COMPLETED_WITH_ERRORS");

    public static readonly JobStatusDataAutomationLibraryIngestionJobSummary Failed = new("FAILED");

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
