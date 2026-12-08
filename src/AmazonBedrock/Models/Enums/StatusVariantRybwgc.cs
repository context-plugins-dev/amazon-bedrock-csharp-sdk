using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the AgentCore Runtime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantRybwgc>))]
public sealed class StatusVariantRybwgc : OpenStringEnum<StatusVariantRybwgc>
{
    private StatusVariantRybwgc(string value) : base(value)
    {
    }

    public static readonly StatusVariantRybwgc Creating = new("CREATING");

    public static readonly StatusVariantRybwgc CreateFailed = new("CREATE_FAILED");

    public static readonly StatusVariantRybwgc Updating = new("UPDATING");

    public static readonly StatusVariantRybwgc UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusVariantRybwgc Ready = new("READY");

    public static readonly StatusVariantRybwgc Deleting = new("DELETING");

    public static readonly StatusVariantRybwgc DeleteFailed = new("DELETE_FAILED");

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
