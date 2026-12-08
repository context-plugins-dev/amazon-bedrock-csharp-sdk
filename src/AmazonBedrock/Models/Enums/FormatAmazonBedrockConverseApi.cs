using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format of the audio data, such as MP3, WAV, FLAC, or other supported audio formats.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatAmazonBedrockConverseApi>))]
public sealed class FormatAmazonBedrockConverseApi : OpenStringEnum<FormatAmazonBedrockConverseApi>
{
    private FormatAmazonBedrockConverseApi(string value) : base(value)
    {
    }

    public static readonly FormatAmazonBedrockConverseApi Mp3 = new("mp3");

    public static readonly FormatAmazonBedrockConverseApi Opus = new("opus");

    public static readonly FormatAmazonBedrockConverseApi Wav = new("wav");

    public static readonly FormatAmazonBedrockConverseApi Aac = new("aac");

    public static readonly FormatAmazonBedrockConverseApi Flac = new("flac");

    public static readonly FormatAmazonBedrockConverseApi Mp4 = new("mp4");

    public static readonly FormatAmazonBedrockConverseApi Ogg = new("ogg");

    public static readonly FormatAmazonBedrockConverseApi Mkv = new("mkv");

    public static readonly FormatAmazonBedrockConverseApi Mka = new("mka");

    public static readonly FormatAmazonBedrockConverseApi XAac = new("x-aac");

    public static readonly FormatAmazonBedrockConverseApi M4A = new("m4a");

    public static readonly FormatAmazonBedrockConverseApi Mpeg = new("mpeg");

    public static readonly FormatAmazonBedrockConverseApi Mpga = new("mpga");

    public static readonly FormatAmazonBedrockConverseApi Pcm = new("pcm");

    public static readonly FormatAmazonBedrockConverseApi Webm = new("webm");

    public TResult Match<TResult>(Func<TResult> onMp3,
        Func<TResult> onOpus,
        Func<TResult> onWav,
        Func<TResult> onAac,
        Func<TResult> onFlac,
        Func<TResult> onMp4,
        Func<TResult> onOgg,
        Func<TResult> onMkv,
        Func<TResult> onMka,
        Func<TResult> onXAac,
        Func<TResult> onM4A,
        Func<TResult> onMpeg,
        Func<TResult> onMpga,
        Func<TResult> onPcm,
        Func<TResult> onWebm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mp3 => onMp3(),
            _ when this == Opus => onOpus(),
            _ when this == Wav => onWav(),
            _ when this == Aac => onAac(),
            _ when this == Flac => onFlac(),
            _ when this == Mp4 => onMp4(),
            _ when this == Ogg => onOgg(),
            _ when this == Mkv => onMkv(),
            _ when this == Mka => onMka(),
            _ when this == XAac => onXAac(),
            _ when this == M4A => onM4A(),
            _ when this == Mpeg => onMpeg(),
            _ when this == Mpga => onMpga(),
            _ when this == Pcm => onPcm(),
            _ when this == Webm => onWebm(),
            _ => otherwise(Value)
        };

    public void Match(Action onMp3,
        Action onOpus,
        Action onWav,
        Action onAac,
        Action onFlac,
        Action onMp4,
        Action onOgg,
        Action onMkv,
        Action onMka,
        Action onXAac,
        Action onM4A,
        Action onMpeg,
        Action onMpga,
        Action onPcm,
        Action onWebm,
        Action<string> otherwise)
    {
        if (this == Mp3) onMp3();
        else if (this == Opus) onOpus();
        else if (this == Wav) onWav();
        else if (this == Aac) onAac();
        else if (this == Flac) onFlac();
        else if (this == Mp4) onMp4();
        else if (this == Ogg) onOgg();
        else if (this == Mkv) onMkv();
        else if (this == Mka) onMka();
        else if (this == XAac) onXAac();
        else if (this == M4A) onM4A();
        else if (this == Mpeg) onMpeg();
        else if (this == Mpga) onMpga();
        else if (this == Pcm) onPcm();
        else if (this == Webm) onWebm();
        else otherwise(Value);
    }
}
