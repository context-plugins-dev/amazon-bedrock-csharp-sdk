using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The logical operator for combining users and groups within this condition. Valid values: AND – Both a user match and a group match are required. OR – Either a user match or a group match is sufficient.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionOperator>))]
public sealed class ConditionOperator : OpenStringEnum<ConditionOperator>
{
    private ConditionOperator(string value) : base(value)
    {
    }

    public static readonly ConditionOperator And = new("AND");

    public static readonly ConditionOperator Or = new("OR");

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
