using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of descriptor associated with this registry record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DescriptorType>))]
public sealed class DescriptorType : OpenStringEnum<DescriptorType>
{
    private DescriptorType(string value) : base(value)
    {
    }

    public static readonly DescriptorType Mcp = new("MCP");

    public static readonly DescriptorType A2A = new("A2A");

    public static readonly DescriptorType Custom = new("CUSTOM");

    public static readonly DescriptorType AgentSkills = new("AGENT_SKILLS");

    public TResult Match<TResult>(Func<TResult> onMcp,
        Func<TResult> onA2A,
        Func<TResult> onCustom,
        Func<TResult> onAgentSkills,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ when this == A2A => onA2A(),
            _ when this == Custom => onCustom(),
            _ when this == AgentSkills => onAgentSkills(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action onA2A, Action onCustom, Action onAgentSkills, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else if (this == A2A) onA2A();
        else if (this == Custom) onCustom();
        else if (this == AgentSkills) onAgentSkills();
        else otherwise(Value);
    }
}
