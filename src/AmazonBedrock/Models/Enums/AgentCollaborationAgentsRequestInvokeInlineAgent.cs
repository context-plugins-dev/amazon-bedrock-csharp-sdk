using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Defines how the inline collaborator agent handles information across multiple collaborator agents to coordinate a final response. The inline collaborator agent can also be the supervisor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentCollaborationAgentsRequestInvokeInlineAgent>))]
public sealed class AgentCollaborationAgentsRequestInvokeInlineAgent : OpenStringEnum<AgentCollaborationAgentsRequestInvokeInlineAgent>
{
    private AgentCollaborationAgentsRequestInvokeInlineAgent(string value) : base(value)
    {
    }

    public static readonly AgentCollaborationAgentsRequestInvokeInlineAgent Supervisor = new("SUPERVISOR");

    public static readonly AgentCollaborationAgentsRequestInvokeInlineAgent SupervisorRouter = new("SUPERVISOR_ROUTER");

    public static readonly AgentCollaborationAgentsRequestInvokeInlineAgent Disabled = new("DISABLED");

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
