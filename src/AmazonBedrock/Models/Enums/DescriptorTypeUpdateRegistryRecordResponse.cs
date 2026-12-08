using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The descriptor type of the updated registry record. Possible values are MCP, A2A, CUSTOM, and AGENT_SKILLS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DescriptorTypeUpdateRegistryRecordResponse>))]
public sealed class DescriptorTypeUpdateRegistryRecordResponse : OpenStringEnum<DescriptorTypeUpdateRegistryRecordResponse>
{
    private DescriptorTypeUpdateRegistryRecordResponse(string value) : base(value)
    {
    }

    public static readonly DescriptorTypeUpdateRegistryRecordResponse Mcp = new("MCP");

    public static readonly DescriptorTypeUpdateRegistryRecordResponse A2A = new("A2A");

    public static readonly DescriptorTypeUpdateRegistryRecordResponse Custom = new("CUSTOM");

    public static readonly DescriptorTypeUpdateRegistryRecordResponse AgentSkills = new("AGENT_SKILLS");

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
