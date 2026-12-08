using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of image in the result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Png = new("png");

    public static readonly Format Jpeg = new("jpeg");

    public static readonly Format Gif = new("gif");

    public static readonly Format Webp = new("webp");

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
