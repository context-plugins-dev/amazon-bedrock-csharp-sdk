using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The mode for selecting which metadata fields to include in the reranking process. Valid values are ALL (use all available metadata fields) or SELECTIVE (use only specified fields).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectionModeAmazonBedrockEvaluationJobsApi>))]
public sealed class SelectionModeAmazonBedrockEvaluationJobsApi : OpenStringEnum<SelectionModeAmazonBedrockEvaluationJobsApi>
{
    private SelectionModeAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly SelectionModeAmazonBedrockEvaluationJobsApi Selective = new("SELECTIVE");

    public static readonly SelectionModeAmazonBedrockEvaluationJobsApi All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onSelective, Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Selective => onSelective(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelective, Action onAll, Action<string> otherwise)
    {
        if (this == Selective) onSelective();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
