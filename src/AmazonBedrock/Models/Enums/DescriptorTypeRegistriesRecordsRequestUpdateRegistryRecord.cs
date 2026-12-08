using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated descriptor type for the registry record. Changing the descriptor type may require updating the descriptors field to match the new type's schema requirements.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord>))]
public sealed class DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord : OpenStringEnum<DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord>
{
    private DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord(string value) : base(value)
    {
    }

    public static readonly DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord Mcp = new("MCP");

    public static readonly DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord A2A = new("A2A");

    public static readonly DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord Custom = new("CUSTOM");

    public static readonly DescriptorTypeRegistriesRecordsRequestUpdateRegistryRecord AgentSkills = new("AGENT_SKILLS");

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
