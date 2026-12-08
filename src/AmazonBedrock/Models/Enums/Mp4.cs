using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mp4>))]
public sealed class Mp4 : OpenStringEnum<Mp4>
{
    private Mp4(string value) : base(value)
    {
    }

    public static readonly Mp4 Image = new("IMAGE");

    public static readonly Mp4 Document = new("DOCUMENT");

    public static readonly Mp4 Audio = new("AUDIO");

    public static readonly Mp4 Video = new("VIDEO");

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
