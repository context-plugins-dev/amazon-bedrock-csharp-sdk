using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source of data used in the request to apply the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceGuardrailVersionApplyRequest>))]
public sealed class SourceGuardrailVersionApplyRequest : OpenStringEnum<SourceGuardrailVersionApplyRequest>
{
    private SourceGuardrailVersionApplyRequest(string value) : base(value)
    {
    }

    public static readonly SourceGuardrailVersionApplyRequest Input = new("INPUT");

    public static readonly SourceGuardrailVersionApplyRequest Output = new("OUTPUT");

    public TResult Match<TResult>(Func<TResult> onInput, Func<TResult> onOutput, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Input => onInput(),
            _ when this == Output => onOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onInput, Action onOutput, Action<string> otherwise)
    {
        if (this == Input) onInput();
        else if (this == Output) onOutput();
        else otherwise(Value);
    }
}
