using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action taken when a match to the regular expression is detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailRegex>))]
public sealed class ActionGuardrailRegex : OpenStringEnum<ActionGuardrailRegex>
{
    private ActionGuardrailRegex(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailRegex Block = new("BLOCK");

    public static readonly ActionGuardrailRegex Anonymize = new("ANONYMIZE");

    public static readonly ActionGuardrailRegex None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlock,
        Func<TResult> onAnonymize,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ when this == Anonymize => onAnonymize(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action onAnonymize, Action onNone, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else if (this == Anonymize) onAnonymize();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
