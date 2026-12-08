using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the A/B test deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteAbTestResponse>))]
public sealed class StatusDeleteAbTestResponse : OpenStringEnum<StatusDeleteAbTestResponse>
{
    private StatusDeleteAbTestResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteAbTestResponse Creating = new("CREATING");

    public static readonly StatusDeleteAbTestResponse Active = new("ACTIVE");

    public static readonly StatusDeleteAbTestResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusDeleteAbTestResponse Updating = new("UPDATING");

    public static readonly StatusDeleteAbTestResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusDeleteAbTestResponse Deleting = new("DELETING");

    public static readonly StatusDeleteAbTestResponse DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusDeleteAbTestResponse Failed = new("FAILED");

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
