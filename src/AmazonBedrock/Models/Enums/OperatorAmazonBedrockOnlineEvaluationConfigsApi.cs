using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The comparison operator to use for filtering.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorAmazonBedrockOnlineEvaluationConfigsApi>))]
public sealed class OperatorAmazonBedrockOnlineEvaluationConfigsApi : OpenStringEnum<OperatorAmazonBedrockOnlineEvaluationConfigsApi>
{
    private OperatorAmazonBedrockOnlineEvaluationConfigsApi(string value) : base(value)
    {
    }

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi EqualsMember = new("Equals");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi NotEquals = new("NotEquals");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi GreaterThan = new("GreaterThan");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi LessThan = new("LessThan");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi GreaterThanOrEqual = new(
        "GreaterThanOrEqual");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi LessThanOrEqual = new("LessThanOrEqual");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi Contains = new("Contains");

    public static readonly OperatorAmazonBedrockOnlineEvaluationConfigsApi NotContains = new("NotContains");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember,
        Action onNotEquals,
        Action onGreaterThan,
        Action onLessThan,
        Action onGreaterThanOrEqual,
        Action onLessThanOrEqual,
        Action onContains,
        Action onNotContains,
        Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else otherwise(Value);
    }
}
