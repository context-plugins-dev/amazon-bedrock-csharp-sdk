using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The trace action details used with the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailTrace>))]
public sealed class ActionGuardrailTrace : OpenStringEnum<ActionGuardrailTrace>
{
    private ActionGuardrailTrace(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailTrace Intervened = new("INTERVENED");

    public static readonly ActionGuardrailTrace None = new("NONE");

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
