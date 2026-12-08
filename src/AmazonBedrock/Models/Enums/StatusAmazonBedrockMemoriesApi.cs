using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the memory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockMemoriesApi>))]
public sealed class StatusAmazonBedrockMemoriesApi : OpenStringEnum<StatusAmazonBedrockMemoriesApi>
{
    private StatusAmazonBedrockMemoriesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockMemoriesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockMemoriesApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockMemoriesApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockMemoriesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockMemoriesApi Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onFailed,
        Action onDeleting,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
