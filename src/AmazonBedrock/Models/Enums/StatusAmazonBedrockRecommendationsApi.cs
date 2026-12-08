using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the recommendation deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockRecommendationsApi>))]
public sealed class StatusAmazonBedrockRecommendationsApi : OpenStringEnum<StatusAmazonBedrockRecommendationsApi>
{
    private StatusAmazonBedrockRecommendationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockRecommendationsApi Pending = new("PENDING");

    public static readonly StatusAmazonBedrockRecommendationsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonBedrockRecommendationsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonBedrockRecommendationsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockRecommendationsApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
