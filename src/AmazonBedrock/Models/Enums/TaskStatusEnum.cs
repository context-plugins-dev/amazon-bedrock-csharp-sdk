using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the task that produced the result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskStatusEnum>))]
public sealed class TaskStatusEnum : OpenStringEnum<TaskStatusEnum>
{
    private TaskStatusEnum(string value) : base(value)
    {
    }

    public static readonly TaskStatusEnum Submitted = new("submitted");

    public static readonly TaskStatusEnum Working = new("working");

    public static readonly TaskStatusEnum Completed = new("completed");

    public static readonly TaskStatusEnum Canceled = new("canceled");

    public static readonly TaskStatusEnum Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onWorking,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Working => onWorking(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onWorking,
        Action onCompleted,
        Action onCanceled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Working) onWorking();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
