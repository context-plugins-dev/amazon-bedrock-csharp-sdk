using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The logical relation between conditions. Valid values: AND – All conditions must match. OR – At least one condition must match.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MemberRelation>))]
public sealed class MemberRelation : OpenStringEnum<MemberRelation>
{
    private MemberRelation(string value) : base(value)
    {
    }

    public static readonly MemberRelation And = new("AND");

    public static readonly MemberRelation Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
