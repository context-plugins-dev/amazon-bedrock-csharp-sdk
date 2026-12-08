using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockDataAutomationProjectsApi>))]
public sealed class StatusAmazonBedrockDataAutomationProjectsApi : OpenStringEnum<StatusAmazonBedrockDataAutomationProjectsApi>
{
    private StatusAmazonBedrockDataAutomationProjectsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockDataAutomationProjectsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonBedrockDataAutomationProjectsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonBedrockDataAutomationProjectsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
