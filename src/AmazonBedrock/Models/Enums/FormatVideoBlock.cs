using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The block's format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatVideoBlock>))]
public sealed class FormatVideoBlock : OpenStringEnum<FormatVideoBlock>
{
    private FormatVideoBlock(string value) : base(value)
    {
    }

    public static readonly FormatVideoBlock Mkv = new("mkv");

    public static readonly FormatVideoBlock Mov = new("mov");

    public static readonly FormatVideoBlock Mp4 = new("mp4");

    public static readonly FormatVideoBlock Webm = new("webm");

    public static readonly FormatVideoBlock Flv = new("flv");

    public static readonly FormatVideoBlock Mpeg = new("mpeg");

    public static readonly FormatVideoBlock Mpg = new("mpg");

    public static readonly FormatVideoBlock Wmv = new("wmv");

    public static readonly FormatVideoBlock ThreeGp = new("three_gp");

    public TResult Match<TResult>(Func<TResult> onMkv,
        Func<TResult> onMov,
        Func<TResult> onMp4,
        Func<TResult> onWebm,
        Func<TResult> onFlv,
        Func<TResult> onMpeg,
        Func<TResult> onMpg,
        Func<TResult> onWmv,
        Func<TResult> onThreeGp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mkv => onMkv(),
            _ when this == Mov => onMov(),
            _ when this == Mp4 => onMp4(),
            _ when this == Webm => onWebm(),
            _ when this == Flv => onFlv(),
            _ when this == Mpeg => onMpeg(),
            _ when this == Mpg => onMpg(),
            _ when this == Wmv => onWmv(),
            _ when this == ThreeGp => onThreeGp(),
            _ => otherwise(Value)
        };

    public void Match(Action onMkv,
        Action onMov,
        Action onMp4,
        Action onWebm,
        Action onFlv,
        Action onMpeg,
        Action onMpg,
        Action onWmv,
        Action onThreeGp,
        Action<string> otherwise)
    {
        if (this == Mkv) onMkv();
        else if (this == Mov) onMov();
        else if (this == Mp4) onMp4();
        else if (this == Webm) onWebm();
        else if (this == Flv) onFlv();
        else if (this == Mpeg) onMpeg();
        else if (this == Mpg) onMpg();
        else if (this == Wmv) onWmv();
        else if (this == ThreeGp) onThreeGp();
        else otherwise(Value);
    }
}
