using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the rate limit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockRateLimitsApi>))]
public sealed class StatusAmazonBedrockRateLimitsApi : OpenStringEnum<StatusAmazonBedrockRateLimitsApi>
{
    private StatusAmazonBedrockRateLimitsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockRateLimitsApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockRateLimitsApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockRateLimitsApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockRateLimitsApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
