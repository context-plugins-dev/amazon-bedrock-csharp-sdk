using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The enforcement mode for the policy engine. Valid values include: LOG_ONLY - The policy engine evaluates each action against your policies and adds traces on whether tool calls would be allowed or denied, but does not enforce the decision. Use this mode to test and validate policies before enabling enforcement. ENFORCE - The policy engine evaluates actions against your policies and enforces decisions by allowing or denying agent operations. Test and validate policies in LOG_ONLY mode before enabling enforcement to avoid unintended denials or adversely affecting production traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode LogOnly = new("LOG_ONLY");

    public static readonly Mode Enforce = new("ENFORCE");

    public TResult Match<TResult>(Func<TResult> onLogOnly, Func<TResult> onEnforce, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LogOnly => onLogOnly(),
            _ when this == Enforce => onEnforce(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogOnly, Action onEnforce, Action<string> otherwise)
    {
        if (this == LogOnly) onLogOnly();
        else if (this == Enforce) onEnforce();
        else otherwise(Value);
    }
}
