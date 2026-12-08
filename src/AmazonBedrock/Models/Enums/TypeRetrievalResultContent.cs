using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of content in the retrieval result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRetrievalResultContent>))]
public sealed class TypeRetrievalResultContent : OpenStringEnum<TypeRetrievalResultContent>
{
    private TypeRetrievalResultContent(string value) : base(value)
    {
    }

    public static readonly TypeRetrievalResultContent Text = new("TEXT");

    public static readonly TypeRetrievalResultContent Image = new("IMAGE");

    public static readonly TypeRetrievalResultContent Row = new("ROW");

    public static readonly TypeRetrievalResultContent Audio = new("AUDIO");

    public static readonly TypeRetrievalResultContent Video = new("VIDEO");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onImage,
        Func<TResult> onRow,
        Func<TResult> onAudio,
        Func<TResult> onVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Image => onImage(),
            _ when this == Row => onRow(),
            _ when this == Audio => onAudio(),
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onText,
        Action onImage,
        Action onRow,
        Action onAudio,
        Action onVideo,
        Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Image) onImage();
        else if (this == Row) onRow();
        else if (this == Audio) onAudio();
        else if (this == Video) onVideo();
        else otherwise(Value);
    }
}
