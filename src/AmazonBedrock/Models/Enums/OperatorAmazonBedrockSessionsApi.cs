using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Operator applied to the event metadata filter expression.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorAmazonBedrockSessionsApi>))]
public sealed class OperatorAmazonBedrockSessionsApi : OpenStringEnum<OperatorAmazonBedrockSessionsApi>
{
    private OperatorAmazonBedrockSessionsApi(string value) : base(value)
    {
    }

    public static readonly OperatorAmazonBedrockSessionsApi EqualsTo = new("EQUALS_TO");

    public static readonly OperatorAmazonBedrockSessionsApi Exists = new("EXISTS");

    public static readonly OperatorAmazonBedrockSessionsApi NotExists = new("NOT_EXISTS");

    public TResult Match<TResult>(Func<TResult> onEqualsTo,
        Func<TResult> onExists,
        Func<TResult> onNotExists,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsTo => onEqualsTo(),
            _ when this == Exists => onExists(),
            _ when this == NotExists => onNotExists(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsTo, Action onExists, Action onNotExists, Action<string> otherwise)
    {
        if (this == EqualsTo) onEqualsTo();
        else if (this == Exists) onExists();
        else if (this == NotExists) onNotExists();
        else otherwise(Value);
    }
}
