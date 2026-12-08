using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The search type for the Model Context Protocol gateway. This field specifies how the gateway handles search operations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchType>))]
public sealed class SearchType : OpenStringEnum<SearchType>
{
    private SearchType(string value) : base(value)
    {
    }

    public static readonly SearchType Semantic = new("SEMANTIC");

    public TResult Match<TResult>(Func<TResult> onSemantic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Semantic => onSemantic(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemantic, Action<string> otherwise)
    {
        if (this == Semantic) onSemantic();
        else otherwise(Value);
    }
}
