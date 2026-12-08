using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format of the image data that will be streamed in subsequent delta events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatImageBlockStart>))]
public sealed class FormatImageBlockStart : OpenStringEnum<FormatImageBlockStart>
{
    private FormatImageBlockStart(string value) : base(value)
    {
    }

    public static readonly FormatImageBlockStart Png = new("png");

    public static readonly FormatImageBlockStart Jpeg = new("jpeg");

    public static readonly FormatImageBlockStart Gif = new("gif");

    public static readonly FormatImageBlockStart Webp = new("webp");

    public TResult Match<TResult>(Func<TResult> onPng,
        Func<TResult> onJpeg,
        Func<TResult> onGif,
        Func<TResult> onWebp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Png => onPng(),
            _ when this == Jpeg => onJpeg(),
            _ when this == Gif => onGif(),
            _ when this == Webp => onWebp(),
            _ => otherwise(Value)
        };

    public void Match(Action onPng, Action onJpeg, Action onGif, Action onWebp, Action<string> otherwise)
    {
        if (this == Png) onPng();
        else if (this == Jpeg) onJpeg();
        else if (this == Gif) onGif();
        else if (this == Webp) onWebp();
        else otherwise(Value);
    }
}
