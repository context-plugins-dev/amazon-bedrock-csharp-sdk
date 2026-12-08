using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeImageExtractionCategory>))]
public sealed class TypeImageExtractionCategory : OpenStringEnum<TypeImageExtractionCategory>
{
    private TypeImageExtractionCategory(string value) : base(value)
    {
    }

    public static readonly TypeImageExtractionCategory ContentModeration = new("CONTENT_MODERATION");

    public static readonly TypeImageExtractionCategory TextDetection = new("TEXT_DETECTION");

    public static readonly TypeImageExtractionCategory Logos = new("LOGOS");

    public TResult Match<TResult>(Func<TResult> onContentModeration,
        Func<TResult> onTextDetection,
        Func<TResult> onLogos,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContentModeration => onContentModeration(),
            _ when this == TextDetection => onTextDetection(),
            _ when this == Logos => onLogos(),
            _ => otherwise(Value)
        };

    public void Match(Action onContentModeration, Action onTextDetection, Action onLogos, Action<string> otherwise)
    {
        if (this == ContentModeration) onContentModeration();
        else if (this == TextDetection) onTextDetection();
        else if (this == Logos) onLogos();
        else otherwise(Value);
    }
}
