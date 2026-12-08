using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether you want the circuit breaker turned on. To turn it off, set this value to DISABLED. The default is ENABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeAmazonBedrockRulesApi>))]
public sealed class ModeAmazonBedrockRulesApi : OpenStringEnum<ModeAmazonBedrockRulesApi>
{
    private ModeAmazonBedrockRulesApi(string value) : base(value)
    {
    }

    public static readonly ModeAmazonBedrockRulesApi Enabled = new("ENABLED");

    public static readonly ModeAmazonBedrockRulesApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
