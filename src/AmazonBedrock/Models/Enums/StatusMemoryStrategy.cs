using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the memory strategy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMemoryStrategy>))]
public sealed class StatusMemoryStrategy : OpenStringEnum<StatusMemoryStrategy>
{
    private StatusMemoryStrategy(string value) : base(value)
    {
    }

    public static readonly StatusMemoryStrategy Creating = new("CREATING");

    public static readonly StatusMemoryStrategy Active = new("ACTIVE");

    public static readonly StatusMemoryStrategy Deleting = new("DELETING");

    public static readonly StatusMemoryStrategy Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onDeleting, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
