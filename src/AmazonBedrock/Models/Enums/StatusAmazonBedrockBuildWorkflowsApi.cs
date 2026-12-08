using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the build workflow (e.g., RUNNING, COMPLETED, FAILED, CANCELLED).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockBuildWorkflowsApi>))]
public sealed class StatusAmazonBedrockBuildWorkflowsApi : OpenStringEnum<StatusAmazonBedrockBuildWorkflowsApi>
{
    private StatusAmazonBedrockBuildWorkflowsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Scheduled = new("SCHEDULED");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi CancelRequested = new("CANCEL_REQUESTED");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Preprocessing = new("PREPROCESSING");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Building = new("BUILDING");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Testing = new("TESTING");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockBuildWorkflowsApi Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onCancelRequested,
        Func<TResult> onPreprocessing,
        Func<TResult> onBuilding,
        Func<TResult> onTesting,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == CancelRequested => onCancelRequested(),
            _ when this == Preprocessing => onPreprocessing(),
            _ when this == Building => onBuilding(),
            _ when this == Testing => onTesting(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onCancelRequested,
        Action onPreprocessing,
        Action onBuilding,
        Action onTesting,
        Action onCompleted,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == CancelRequested) onCancelRequested();
        else if (this == Preprocessing) onPreprocessing();
        else if (this == Building) onBuilding();
        else if (this == Testing) onTesting();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
