using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the scope of the output that you get in the response. Set to FULL to return the entire output, including any detected and non-detected entries in the response for enhanced debugging. Note that the full output scope doesn't apply to word filters or regex in sensitive information filters. It does apply to all other filtering policies, including sensitive information with filters that can detect personally identifiable information (PII).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputScope>))]
public sealed class OutputScope : OpenStringEnum<OutputScope>
{
    private OutputScope(string value) : base(value)
    {
    }

    public static readonly OutputScope Interventions = new("INTERVENTIONS");

    public static readonly OutputScope Full = new("FULL");

    public TResult Match<TResult>(Func<TResult> onInterventions,
        Func<TResult> onFull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interventions => onInterventions(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterventions, Action onFull, Action<string> otherwise)
    {
        if (this == Interventions) onInterventions();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
