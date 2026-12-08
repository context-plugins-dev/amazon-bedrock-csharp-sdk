using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current enforcement mode of the policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnforcementModeVariantJagszc>))]
public sealed class EnforcementModeVariantJagszc : OpenStringEnum<EnforcementModeVariantJagszc>
{
    private EnforcementModeVariantJagszc(string value) : base(value)
    {
    }

    public static readonly EnforcementModeVariantJagszc Active = new("ACTIVE");

    public static readonly EnforcementModeVariantJagszc LogOnly = new("LOG_ONLY");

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
