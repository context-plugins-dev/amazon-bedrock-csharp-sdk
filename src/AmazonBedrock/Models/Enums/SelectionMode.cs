using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to consider all metadata when reranking, or only the metadata that you select. If you specify SELECTIVE, include the selectiveModeConfiguration field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectionMode>))]
public sealed class SelectionMode : OpenStringEnum<SelectionMode>
{
    private SelectionMode(string value) : base(value)
    {
    }

    public static readonly SelectionMode Selective = new("SELECTIVE");

    public static readonly SelectionMode All = new("ALL");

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
