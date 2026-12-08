using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the memory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusBedrockAgentcoreControlMemory>))]
public sealed class StatusBedrockAgentcoreControlMemory : OpenStringEnum<StatusBedrockAgentcoreControlMemory>
{
    private StatusBedrockAgentcoreControlMemory(string value) : base(value)
    {
    }

    public static readonly StatusBedrockAgentcoreControlMemory Creating = new("CREATING");

    public static readonly StatusBedrockAgentcoreControlMemory Active = new("ACTIVE");

    public static readonly StatusBedrockAgentcoreControlMemory Failed = new("FAILED");

    public static readonly StatusBedrockAgentcoreControlMemory Deleting = new("DELETING");

    public static readonly StatusBedrockAgentcoreControlMemory Updating = new("UPDATING");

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
