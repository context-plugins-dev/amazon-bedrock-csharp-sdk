using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Jpeg>))]
public sealed class Jpeg : OpenStringEnum<Jpeg>
{
    private Jpeg(string value) : base(value)
    {
    }

    public static readonly Jpeg Image = new("IMAGE");

    public static readonly Jpeg Document = new("DOCUMENT");

    public static readonly Jpeg Audio = new("AUDIO");

    public static readonly Jpeg Video = new("VIDEO");

    public TResult Match<TResult>(Func<TResult> onImage,
        Func<TResult> onDocument,
        Func<TResult> onAudio,
        Func<TResult> onVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Image => onImage(),
            _ when this == Document => onDocument(),
            _ when this == Audio => onAudio(),
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onImage, Action onDocument, Action onAudio, Action onVideo, Action<string> otherwise)
    {
        if (this == Image) onImage();
        else if (this == Document) onDocument();
        else if (this == Audio) onAudio();
        else if (this == Video) onVideo();
        else otherwise(Value);
    }
}
