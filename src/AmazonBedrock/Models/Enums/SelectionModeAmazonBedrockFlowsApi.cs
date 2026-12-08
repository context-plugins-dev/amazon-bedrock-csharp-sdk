using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The mode for selecting metadata fields for reranking.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectionModeAmazonBedrockFlowsApi>))]
public sealed class SelectionModeAmazonBedrockFlowsApi : OpenStringEnum<SelectionModeAmazonBedrockFlowsApi>
{
    private SelectionModeAmazonBedrockFlowsApi(string value) : base(value)
    {
    }

    public static readonly SelectionModeAmazonBedrockFlowsApi Selective = new("SELECTIVE");

    public static readonly SelectionModeAmazonBedrockFlowsApi All = new("ALL");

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
