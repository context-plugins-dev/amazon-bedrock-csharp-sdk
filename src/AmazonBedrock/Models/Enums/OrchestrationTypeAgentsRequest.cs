using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the type of orchestration strategy for the agent. This is set to DEFAULT orchestration type, by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrchestrationTypeAgentsRequest>))]
public sealed class OrchestrationTypeAgentsRequest : OpenStringEnum<OrchestrationTypeAgentsRequest>
{
    private OrchestrationTypeAgentsRequest(string value) : base(value)
    {
    }

    public static readonly OrchestrationTypeAgentsRequest Default = new("DEFAULT");

    public static readonly OrchestrationTypeAgentsRequest CustomOrchestration = new("CUSTOM_ORCHESTRATION");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onCustomOrchestration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == CustomOrchestration => onCustomOrchestration(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onCustomOrchestration, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == CustomOrchestration) onCustomOrchestration();
        else otherwise(Value);
    }
}
