using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the agent runtime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockRuntimesApi>))]
public sealed class StatusAmazonBedrockRuntimesApi : OpenStringEnum<StatusAmazonBedrockRuntimesApi>
{
    private StatusAmazonBedrockRuntimesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockRuntimesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockRuntimesApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonBedrockRuntimesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockRuntimesApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusAmazonBedrockRuntimesApi Ready = new("READY");

    public static readonly StatusAmazonBedrockRuntimesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockRuntimesApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onReady,
        Action onDeleting,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
