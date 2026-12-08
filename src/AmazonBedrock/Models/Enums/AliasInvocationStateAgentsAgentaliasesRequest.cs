using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The invocation state for the agent alias. To pause the agent alias, set the value to REJECT_INVOCATIONS. To start the agent alias running again, set the value to ACCEPT_INVOCATIONS. Use the GetAgentAlias, or ListAgentAliases, operation to get the invocation state of an agent alias.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AliasInvocationStateAgentsAgentaliasesRequest>))]
public sealed class AliasInvocationStateAgentsAgentaliasesRequest : OpenStringEnum<AliasInvocationStateAgentsAgentaliasesRequest>
{
    private AliasInvocationStateAgentsAgentaliasesRequest(string value) : base(value)
    {
    }

    public static readonly AliasInvocationStateAgentsAgentaliasesRequest AcceptInvocations = new("ACCEPT_INVOCATIONS");

    public static readonly AliasInvocationStateAgentsAgentaliasesRequest RejectInvocations = new("REJECT_INVOCATIONS");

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
