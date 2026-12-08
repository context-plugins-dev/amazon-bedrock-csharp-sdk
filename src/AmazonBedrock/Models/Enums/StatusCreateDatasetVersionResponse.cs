using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Always UPDATING immediately after this call. Poll GetDataset until status transitions to ACTIVE or UPDATE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreateDatasetVersionResponse>))]
public sealed class StatusCreateDatasetVersionResponse : OpenStringEnum<StatusCreateDatasetVersionResponse>
{
    private StatusCreateDatasetVersionResponse(string value) : base(value)
    {
    }

    public static readonly StatusCreateDatasetVersionResponse Creating = new("CREATING");

    public static readonly StatusCreateDatasetVersionResponse Updating = new("UPDATING");

    public static readonly StatusCreateDatasetVersionResponse Deleting = new("DELETING");

    public static readonly StatusCreateDatasetVersionResponse Active = new("ACTIVE");

    public static readonly StatusCreateDatasetVersionResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCreateDatasetVersionResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusCreateDatasetVersionResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
