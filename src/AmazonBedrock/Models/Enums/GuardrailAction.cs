using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies if there is a guardrail intervention in the response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GuardrailAction>))]
public sealed class GuardrailAction : OpenStringEnum<GuardrailAction>
{
    private GuardrailAction(string value) : base(value)
    {
    }

    public static readonly GuardrailAction Intervened = new("INTERVENED");

    public static readonly GuardrailAction None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onIntervened, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Intervened => onIntervened(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntervened, Action onNone, Action<string> otherwise)
    {
        if (this == Intervened) onIntervened();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
