using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the metadata attribute. The type determines how the attribute can be used in filter expressions and reranking.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockEvaluationJobsApi>))]
public sealed class TypeAmazonBedrockEvaluationJobsApi : OpenStringEnum<TypeAmazonBedrockEvaluationJobsApi>
{
    private TypeAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockEvaluationJobsApi String = new("STRING");

    public static readonly TypeAmazonBedrockEvaluationJobsApi Number = new("NUMBER");

    public static readonly TypeAmazonBedrockEvaluationJobsApi Boolean = new("BOOLEAN");

    public static readonly TypeAmazonBedrockEvaluationJobsApi StringList = new("STRING_LIST");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onBoolean,
        Func<TResult> onStringList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Boolean => onBoolean(),
            _ when this == StringList => onStringList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action onBoolean, Action onStringList, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Boolean) onBoolean();
        else if (this == StringList) onStringList();
        else otherwise(Value);
    }
}
