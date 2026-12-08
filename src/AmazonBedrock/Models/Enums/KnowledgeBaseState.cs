using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to use the knowledge base or not when sending an InvokeAgent request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KnowledgeBaseState>))]
public sealed class KnowledgeBaseState : OpenStringEnum<KnowledgeBaseState>
{
    private KnowledgeBaseState(string value) : base(value)
    {
    }

    public static readonly KnowledgeBaseState Enabled = new("ENABLED");

    public static readonly KnowledgeBaseState Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
