using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Current status of the deployment update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus Updating = new("Updating");

    public static readonly UpdateStatus UpdateCompleted = new("UpdateCompleted");

    public static readonly UpdateStatus UpdateFailed = new("UpdateFailed");

    public TResult Match<TResult>(Func<TResult> onUpdating,
        Func<TResult> onUpdateCompleted,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Updating => onUpdating(),
            _ when this == UpdateCompleted => onUpdateCompleted(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdating, Action onUpdateCompleted, Action onUpdateFailed, Action<string> otherwise)
    {
        if (this == Updating) onUpdating();
        else if (this == UpdateCompleted) onUpdateCompleted();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
