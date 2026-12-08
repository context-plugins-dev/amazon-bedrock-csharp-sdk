using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The match operator. StringEquals requires an exact match. StringLike supports wildcard patterns using * and ?.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorAmazonBedrockRulesApi>))]
public sealed class OperatorAmazonBedrockRulesApi : OpenStringEnum<OperatorAmazonBedrockRulesApi>
{
    private OperatorAmazonBedrockRulesApi(string value) : base(value)
    {
    }

    public static readonly OperatorAmazonBedrockRulesApi StringEquals = new("StringEquals");

    public static readonly OperatorAmazonBedrockRulesApi StringLike = new("StringLike");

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
