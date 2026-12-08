using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The ownership type of the guardrail, indicating whether it is owned by the requesting account or is a cross-account guardrail shared from another AWS account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GuardrailOwnership>))]
public sealed class GuardrailOwnership : OpenStringEnum<GuardrailOwnership>
{
    private GuardrailOwnership(string value) : base(value)
    {
    }

    public static readonly GuardrailOwnership Self = new("SELF");

    public static readonly GuardrailOwnership CrossAccount = new("CROSS_ACCOUNT");

    public TResult Match<TResult>(Func<TResult> onSelf,
        Func<TResult> onCrossAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Self => onSelf(),
            _ when this == CrossAccount => onCrossAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelf, Action onCrossAccount, Action<string> otherwise)
    {
        if (this == Self) onSelf();
        else if (this == CrossAccount) onCrossAccount();
        else otherwise(Value);
    }
}
