using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The enforcement mode of the created policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnforcementModeAmazonBedrockPoliciesApi>))]
public sealed class EnforcementModeAmazonBedrockPoliciesApi : OpenStringEnum<EnforcementModeAmazonBedrockPoliciesApi>
{
    private EnforcementModeAmazonBedrockPoliciesApi(string value) : base(value)
    {
    }

    public static readonly EnforcementModeAmazonBedrockPoliciesApi Active = new("ACTIVE");

    public static readonly EnforcementModeAmazonBedrockPoliciesApi LogOnly = new("LOG_ONLY");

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
