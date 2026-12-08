using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Defines the relationship between the claim field value and the value or values you're matching for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClaimMatchOperator>))]
public sealed class ClaimMatchOperator : OpenStringEnum<ClaimMatchOperator>
{
    private ClaimMatchOperator(string value) : base(value)
    {
    }

    public static readonly ClaimMatchOperator EqualsMember = new("EQUALS");

    public static readonly ClaimMatchOperator Contains = new("CONTAINS");

    public static readonly ClaimMatchOperator ContainsAny = new("CONTAINS_ANY");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onContains,
        Func<TResult> onContainsAny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == Contains => onContains(),
            _ when this == ContainsAny => onContainsAny(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onContains, Action onContainsAny, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == Contains) onContains();
        else if (this == ContainsAny) onContainsAny();
        else otherwise(Value);
    }
}
