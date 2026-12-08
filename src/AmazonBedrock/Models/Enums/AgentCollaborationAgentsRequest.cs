using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The agent's collaboration role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentCollaborationAgentsRequest>))]
public sealed class AgentCollaborationAgentsRequest : OpenStringEnum<AgentCollaborationAgentsRequest>
{
    private AgentCollaborationAgentsRequest(string value) : base(value)
    {
    }

    public static readonly AgentCollaborationAgentsRequest Supervisor = new("SUPERVISOR");

    public static readonly AgentCollaborationAgentsRequest SupervisorRouter = new("SUPERVISOR_ROUTER");

    public static readonly AgentCollaborationAgentsRequest Disabled = new("DISABLED");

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
