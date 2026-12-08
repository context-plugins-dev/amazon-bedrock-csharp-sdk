using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the policy engine deletion operation. This provides status about any issues that occurred during the deletion process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeletePolicyEngineResponse>))]
public sealed class StatusDeletePolicyEngineResponse : OpenStringEnum<StatusDeletePolicyEngineResponse>
{
    private StatusDeletePolicyEngineResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeletePolicyEngineResponse Creating = new("CREATING");

    public static readonly StatusDeletePolicyEngineResponse Active = new("ACTIVE");

    public static readonly StatusDeletePolicyEngineResponse Updating = new("UPDATING");

    public static readonly StatusDeletePolicyEngineResponse Deleting = new("DELETING");

    public static readonly StatusDeletePolicyEngineResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusDeletePolicyEngineResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusDeletePolicyEngineResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
