using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The operator to use when comparing the requested model to the value: StringEquals – Requires an exact match. StringLike – Supports wildcard patterns using * and ?. This is the default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorMatchModelEntry>))]
public sealed class OperatorMatchModelEntry : OpenStringEnum<OperatorMatchModelEntry>
{
    private OperatorMatchModelEntry(string value) : base(value)
    {
    }

    public static readonly OperatorMatchModelEntry StringEquals = new("StringEquals");

    public static readonly OperatorMatchModelEntry StringLike = new("StringLike");

    public TResult Match<TResult>(Func<TResult> onStringEquals,
        Func<TResult> onStringLike,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StringEquals => onStringEquals(),
            _ when this == StringLike => onStringLike(),
            _ => otherwise(Value)
        };

    public void Match(Action onStringEquals, Action onStringLike, Action<string> otherwise)
    {
        if (this == StringEquals) onStringEquals();
        else if (this == StringLike) onStringLike();
        else otherwise(Value);
    }
}
