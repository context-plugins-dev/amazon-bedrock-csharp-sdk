using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ByOutputModality>))]
public sealed class ByOutputModality : OpenStringEnum<ByOutputModality>
{
    private ByOutputModality(string value) : base(value)
    {
    }

    public static readonly ByOutputModality Text = new("TEXT");

    public static readonly ByOutputModality Image = new("IMAGE");

    public static readonly ByOutputModality Embedding = new("EMBEDDING");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onImage,
        Func<TResult> onEmbedding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Image => onImage(),
            _ when this == Embedding => onEmbedding(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onImage, Action onEmbedding, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Image) onImage();
        else if (this == Embedding) onEmbedding();
        else otherwise(Value);
    }
}
