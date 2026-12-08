using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The category of the detected logical issue, such as statements that are always true or always false.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailAutomatedReasoningLogicWarning>))]
public sealed class TypeGuardrailAutomatedReasoningLogicWarning : OpenStringEnum<TypeGuardrailAutomatedReasoningLogicWarning>
{
    private TypeGuardrailAutomatedReasoningLogicWarning(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailAutomatedReasoningLogicWarning AlwaysFalse = new("ALWAYS_FALSE");

    public static readonly TypeGuardrailAutomatedReasoningLogicWarning AlwaysTrue = new("ALWAYS_TRUE");

    public TResult Match<TResult>(Func<TResult> onAlwaysFalse,
        Func<TResult> onAlwaysTrue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AlwaysFalse => onAlwaysFalse(),
            _ when this == AlwaysTrue => onAlwaysTrue(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlwaysFalse, Action onAlwaysTrue, Action<string> otherwise)
    {
        if (this == AlwaysFalse) onAlwaysFalse();
        else if (this == AlwaysTrue) onAlwaysTrue();
        else otherwise(Value);
    }
}
