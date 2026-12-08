using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The enforcement mode for the policy. Run this policy in LOG_ONLY mode to collect data on how it affects your application. Once you are satisfied with the data gathered, switch the policy to ACTIVE. If you omit this field, the policy's existing enforcement mode is unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy>))]
public sealed class EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy : OpenStringEnum<EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy>
{
    private EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy(string value) : base(value)
    {
    }

    public static readonly EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy Active = new("ACTIVE");

    public static readonly EnforcementModePolicyEnginesPoliciesRequestUpdatePolicy LogOnly = new("LOG_ONLY");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onLogOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == LogOnly => onLogOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onLogOnly, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == LogOnly) onLogOnly();
        else otherwise(Value);
    }
}
