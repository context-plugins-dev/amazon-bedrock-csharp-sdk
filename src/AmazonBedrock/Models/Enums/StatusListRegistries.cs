using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListRegistries>))]
public sealed class StatusListRegistries : OpenStringEnum<StatusListRegistries>
{
    private StatusListRegistries(string value) : base(value)
    {
    }

    public static readonly StatusListRegistries Creating = new("CREATING");

    public static readonly StatusListRegistries Ready = new("READY");

    public static readonly StatusListRegistries Updating = new("UPDATING");

    public static readonly StatusListRegistries CreateFailed = new("CREATE_FAILED");

    public static readonly StatusListRegistries UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusListRegistries Deleting = new("DELETING");

    public static readonly StatusListRegistries DeleteFailed = new("DELETE_FAILED");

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
