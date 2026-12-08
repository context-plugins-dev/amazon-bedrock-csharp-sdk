using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The guardrail action to configure when matching regular expression is detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailRegexConfig>))]
public sealed class ActionGuardrailRegexConfig : OpenStringEnum<ActionGuardrailRegexConfig>
{
    private ActionGuardrailRegexConfig(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailRegexConfig Block = new("BLOCK");

    public static readonly ActionGuardrailRegexConfig Anonymize = new("ANONYMIZE");

    public static readonly ActionGuardrailRegexConfig None = new("NONE");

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
