using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The agent's collaboration settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentCollaboration>))]
public sealed class AgentCollaboration : OpenStringEnum<AgentCollaboration>
{
    private AgentCollaboration(string value) : base(value)
    {
    }

    public static readonly AgentCollaboration Supervisor = new("SUPERVISOR");

    public static readonly AgentCollaboration SupervisorRouter = new("SUPERVISOR_ROUTER");

    public static readonly AgentCollaboration Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onSupervisor,
        Func<TResult> onSupervisorRouter,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Supervisor => onSupervisor(),
            _ when this == SupervisorRouter => onSupervisorRouter(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onSupervisor, Action onSupervisorRouter, Action onDisabled, Action<string> otherwise)
    {
        if (this == Supervisor) onSupervisor();
        else if (this == SupervisorRouter) onSupervisorRouter();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
