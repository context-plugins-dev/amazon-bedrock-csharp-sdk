using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the evaluator deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteEvaluatorResponse>))]
public sealed class StatusDeleteEvaluatorResponse : OpenStringEnum<StatusDeleteEvaluatorResponse>
{
    private StatusDeleteEvaluatorResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteEvaluatorResponse Active = new("ACTIVE");

    public static readonly StatusDeleteEvaluatorResponse Creating = new("CREATING");

    public static readonly StatusDeleteEvaluatorResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusDeleteEvaluatorResponse Updating = new("UPDATING");

    public static readonly StatusDeleteEvaluatorResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusDeleteEvaluatorResponse Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
