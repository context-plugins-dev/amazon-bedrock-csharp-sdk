using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the online evaluation configuration deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteOnlineEvaluationConfigResponse>))]
public sealed class StatusDeleteOnlineEvaluationConfigResponse : OpenStringEnum<StatusDeleteOnlineEvaluationConfigResponse>
{
    private StatusDeleteOnlineEvaluationConfigResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteOnlineEvaluationConfigResponse Active = new("ACTIVE");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse Creating = new("CREATING");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse Updating = new("UPDATING");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse Deleting = new("DELETING");

    public static readonly StatusDeleteOnlineEvaluationConfigResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
