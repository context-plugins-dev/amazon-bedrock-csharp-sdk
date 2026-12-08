using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the orchestration strategy for the agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrchestrationType>))]
public sealed class OrchestrationType : OpenStringEnum<OrchestrationType>
{
    private OrchestrationType(string value) : base(value)
    {
    }

    public static readonly OrchestrationType Default = new("DEFAULT");

    public static readonly OrchestrationType CustomOrchestration = new("CUSTOM_ORCHESTRATION");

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
