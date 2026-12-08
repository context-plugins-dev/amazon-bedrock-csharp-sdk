using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the registry, set to DELETING when deletion is initiated. For a list of all possible registry statuses, see the RegistryStatus data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockRegistriesApi>))]
public sealed class StatusAmazonBedrockRegistriesApi : OpenStringEnum<StatusAmazonBedrockRegistriesApi>
{
    private StatusAmazonBedrockRegistriesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockRegistriesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockRegistriesApi Ready = new("READY");

    public static readonly StatusAmazonBedrockRegistriesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockRegistriesApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonBedrockRegistriesApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAmazonBedrockRegistriesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockRegistriesApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onReady,
        Func<TResult> onUpdating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Ready => onReady(),
            _ when this == Updating => onUpdating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onReady,
        Action onUpdating,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleting,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Ready) onReady();
        else if (this == Updating) onUpdating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
