using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeVideoExtractionCategory>))]
public sealed class TypeVideoExtractionCategory : OpenStringEnum<TypeVideoExtractionCategory>
{
    private TypeVideoExtractionCategory(string value) : base(value)
    {
    }

    public static readonly TypeVideoExtractionCategory ContentModeration = new("CONTENT_MODERATION");

    public static readonly TypeVideoExtractionCategory TextDetection = new("TEXT_DETECTION");

    public static readonly TypeVideoExtractionCategory Transcript = new("TRANSCRIPT");

    public static readonly TypeVideoExtractionCategory Logos = new("LOGOS");

    public TResult Match<TResult>(Func<TResult> onContentModeration,
        Func<TResult> onTextDetection,
        Func<TResult> onTranscript,
        Func<TResult> onLogos,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContentModeration => onContentModeration(),
            _ when this == TextDetection => onTextDetection(),
            _ when this == Transcript => onTranscript(),
            _ when this == Logos => onLogos(),
            _ => otherwise(Value)
        };

    public void Match(Action onContentModeration,
        Action onTextDetection,
        Action onTranscript,
        Action onLogos,
        Action<string> otherwise)
    {
        if (this == ContentModeration) onContentModeration();
        else if (this == TextDetection) onTextDetection();
        else if (this == Transcript) onTranscript();
        else if (this == Logos) onLogos();
        else otherwise(Value);
    }
}
