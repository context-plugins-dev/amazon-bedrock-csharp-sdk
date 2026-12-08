using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the AgentCore Memory resource deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteMemoryOutput>))]
public sealed class StatusDeleteMemoryOutput : OpenStringEnum<StatusDeleteMemoryOutput>
{
    private StatusDeleteMemoryOutput(string value) : base(value)
    {
    }

    public static readonly StatusDeleteMemoryOutput Creating = new("CREATING");

    public static readonly StatusDeleteMemoryOutput Active = new("ACTIVE");

    public static readonly StatusDeleteMemoryOutput Failed = new("FAILED");

    public static readonly StatusDeleteMemoryOutput Deleting = new("DELETING");

    public static readonly StatusDeleteMemoryOutput Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onFailed,
        Action onDeleting,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
