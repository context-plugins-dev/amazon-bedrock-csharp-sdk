using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to enable parsing of multimodal data, including both text and/or images.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParsingModality>))]
public sealed class ParsingModality : OpenStringEnum<ParsingModality>
{
    private ParsingModality(string value) : base(value)
    {
    }

    public static readonly ParsingModality Multimodal = new("MULTIMODAL");

    public TResult Match<TResult>(Func<TResult> onMultimodal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Multimodal => onMultimodal(),
            _ => otherwise(Value)
        };

    public void Match(Action onMultimodal, Action<string> otherwise)
    {
        if (this == Multimodal) onMultimodal();
        else otherwise(Value);
    }
}
