using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format of the input image. Supported formats include png, gif, jpeg, and webp.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatInputImage>))]
public sealed class FormatInputImage : OpenStringEnum<FormatInputImage>
{
    private FormatInputImage(string value) : base(value)
    {
    }

    public static readonly FormatInputImage Png = new("png");

    public static readonly FormatInputImage Jpeg = new("jpeg");

    public static readonly FormatInputImage Gif = new("gif");

    public static readonly FormatInputImage Webp = new("webp");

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
