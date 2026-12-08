using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The invocation state for the agent alias. If the agent alias is running, the value is ACCEPT_INVOCATIONS. If the agent alias is paused, the value is REJECT_INVOCATIONS. Use the UpdateAgentAlias operation to change the invocation state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AliasInvocationState>))]
public sealed class AliasInvocationState : OpenStringEnum<AliasInvocationState>
{
    private AliasInvocationState(string value) : base(value)
    {
    }

    public static readonly AliasInvocationState AcceptInvocations = new("ACCEPT_INVOCATIONS");

    public static readonly AliasInvocationState RejectInvocations = new("REJECT_INVOCATIONS");

    public TResult Match<TResult>(Func<TResult> onAcceptInvocations,
        Func<TResult> onRejectInvocations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AcceptInvocations => onAcceptInvocations(),
            _ when this == RejectInvocations => onRejectInvocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAcceptInvocations, Action onRejectInvocations, Action<string> otherwise)
    {
        if (this == AcceptInvocations) onAcceptInvocations();
        else if (this == RejectInvocations) onRejectInvocations();
        else otherwise(Value);
    }
}
