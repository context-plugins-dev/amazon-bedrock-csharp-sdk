using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the configuration bundle deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockConfigurationBundlesApi>))]
public sealed class StatusAmazonBedrockConfigurationBundlesApi : OpenStringEnum<StatusAmazonBedrockConfigurationBundlesApi>
{
    private StatusAmazonBedrockConfigurationBundlesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockConfigurationBundlesApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockConfigurationBundlesApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
