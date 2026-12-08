using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The descriptor type of the registry record. MCP - Model Context Protocol descriptor for MCP-compatible servers and tools. A2A - Agent-to-Agent protocol descriptor. CUSTOM - Custom descriptor type for resources such as APIs, Lambda functions, or servers not conforming to a standard protocol. AGENT_SKILLS - Agent skills descriptor for defining agent skill definitions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DescriptorTypeRegistriesRecordsRequest>))]
public sealed class DescriptorTypeRegistriesRecordsRequest : OpenStringEnum<DescriptorTypeRegistriesRecordsRequest>
{
    private DescriptorTypeRegistriesRecordsRequest(string value) : base(value)
    {
    }

    public static readonly DescriptorTypeRegistriesRecordsRequest Mcp = new("MCP");

    public static readonly DescriptorTypeRegistriesRecordsRequest A2A = new("A2A");

    public static readonly DescriptorTypeRegistriesRecordsRequest Custom = new("CUSTOM");

    public static readonly DescriptorTypeRegistriesRecordsRequest AgentSkills = new("AGENT_SKILLS");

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
