using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the payment manager. Possible values include CREATING, READY, UPDATING, DELETING, CREATE_FAILED, UPDATE_FAILED, and DELETE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreating>))]
public sealed class StatusCreating : OpenStringEnum<StatusCreating>
{
    private StatusCreating(string value) : base(value)
    {
    }

    public static readonly StatusCreating Creating = new("CREATING");

    public static readonly StatusCreating Updating = new("UPDATING");

    public static readonly StatusCreating Deleting = new("DELETING");

    public static readonly StatusCreating Ready = new("READY");

    public static readonly StatusCreating CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCreating UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusCreating DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onReady,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Ready => onReady(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onReady,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Ready) onReady();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
