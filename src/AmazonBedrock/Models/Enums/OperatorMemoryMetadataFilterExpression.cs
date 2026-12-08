using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The relationship between the metadata key and value to match when applying the metadata filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorMemoryMetadataFilterExpression>))]
public sealed class OperatorMemoryMetadataFilterExpression : OpenStringEnum<OperatorMemoryMetadataFilterExpression>
{
    private OperatorMemoryMetadataFilterExpression(string value) : base(value)
    {
    }

    public static readonly OperatorMemoryMetadataFilterExpression EqualsTo = new("EQUALS_TO");

    public static readonly OperatorMemoryMetadataFilterExpression Exists = new("EXISTS");

    public static readonly OperatorMemoryMetadataFilterExpression NotExists = new("NOT_EXISTS");

    public static readonly OperatorMemoryMetadataFilterExpression Before = new("BEFORE");

    public static readonly OperatorMemoryMetadataFilterExpression After = new("AFTER");

    public static readonly OperatorMemoryMetadataFilterExpression Contains = new("CONTAINS");

    public static readonly OperatorMemoryMetadataFilterExpression GreaterThan = new("GREATER_THAN");

    public static readonly OperatorMemoryMetadataFilterExpression GreaterThanOrEquals = new("GREATER_THAN_OR_EQUALS");

    public static readonly OperatorMemoryMetadataFilterExpression LessThan = new("LESS_THAN");

    public static readonly OperatorMemoryMetadataFilterExpression LessThanOrEquals = new("LESS_THAN_OR_EQUALS");

    public TResult Match<TResult>(Func<TResult> onEqualsTo,
        Func<TResult> onExists,
        Func<TResult> onNotExists,
        Func<TResult> onBefore,
        Func<TResult> onAfter,
        Func<TResult> onContains,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanOrEquals,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEquals,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsTo => onEqualsTo(),
            _ when this == Exists => onExists(),
            _ when this == NotExists => onNotExists(),
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ when this == Contains => onContains(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanOrEquals => onGreaterThanOrEquals(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEquals => onLessThanOrEquals(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsTo,
        Action onExists,
        Action onNotExists,
        Action onBefore,
        Action onAfter,
        Action onContains,
        Action onGreaterThan,
        Action onGreaterThanOrEquals,
        Action onLessThan,
        Action onLessThanOrEquals,
        Action<string> otherwise)
    {
        if (this == EqualsTo) onEqualsTo();
        else if (this == Exists) onExists();
        else if (this == NotExists) onNotExists();
        else if (this == Before) onBefore();
        else if (this == After) onAfter();
        else if (this == Contains) onContains();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanOrEquals) onGreaterThanOrEquals();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEquals) onLessThanOrEquals();
        else otherwise(Value);
    }
}
