using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the A/B test.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantWxsnwb>))]
public sealed class StatusVariantWxsnwb : OpenStringEnum<StatusVariantWxsnwb>
{
    private StatusVariantWxsnwb(string value) : base(value)
    {
    }

    public static readonly StatusVariantWxsnwb Creating = new("CREATING");

    public static readonly StatusVariantWxsnwb Active = new("ACTIVE");

    public static readonly StatusVariantWxsnwb CreateFailed = new("CREATE_FAILED");

    public static readonly StatusVariantWxsnwb Updating = new("UPDATING");

    public static readonly StatusVariantWxsnwb UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusVariantWxsnwb Deleting = new("DELETING");

    public static readonly StatusVariantWxsnwb DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusVariantWxsnwb Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action onDeleteFailed,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
