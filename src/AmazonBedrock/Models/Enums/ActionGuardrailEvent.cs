using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The guardrail action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailEvent>))]
public sealed class ActionGuardrailEvent : OpenStringEnum<ActionGuardrailEvent>
{
    private ActionGuardrailEvent(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailEvent Intervened = new("INTERVENED");

    public static readonly ActionGuardrailEvent None = new("NONE");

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
