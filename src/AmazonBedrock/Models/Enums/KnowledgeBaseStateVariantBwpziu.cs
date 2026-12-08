using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the agent uses the knowledge base or not when sending an InvokeAgent request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KnowledgeBaseStateVariantBwpziu>))]
public sealed class KnowledgeBaseStateVariantBwpziu : OpenStringEnum<KnowledgeBaseStateVariantBwpziu>
{
    private KnowledgeBaseStateVariantBwpziu(string value) : base(value)
    {
    }

    public static readonly KnowledgeBaseStateVariantBwpziu Enabled = new("ENABLED");

    public static readonly KnowledgeBaseStateVariantBwpziu Disabled = new("DISABLED");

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
