using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the consent portal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockIdentitiesApi>))]
public sealed class StatusAmazonBedrockIdentitiesApi : OpenStringEnum<StatusAmazonBedrockIdentitiesApi>
{
    private StatusAmazonBedrockIdentitiesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockIdentitiesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockIdentitiesApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockIdentitiesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockIdentitiesApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAmazonBedrockIdentitiesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockIdentitiesApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
