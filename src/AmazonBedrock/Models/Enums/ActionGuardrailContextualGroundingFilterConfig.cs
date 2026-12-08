using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the action to take when content fails the contextual grounding evaluation. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailContextualGroundingFilterConfig>))]
public sealed class ActionGuardrailContextualGroundingFilterConfig : OpenStringEnum<ActionGuardrailContextualGroundingFilterConfig>
{
    private ActionGuardrailContextualGroundingFilterConfig(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailContextualGroundingFilterConfig Block = new("BLOCK");

    public static readonly ActionGuardrailContextualGroundingFilterConfig None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlock, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action onNone, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
