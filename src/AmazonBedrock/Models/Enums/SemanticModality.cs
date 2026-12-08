using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Detected semantic modality
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SemanticModality>))]
public sealed class SemanticModality : OpenStringEnum<SemanticModality>
{
    private SemanticModality(string value) : base(value)
    {
    }

    public static readonly SemanticModality Document = new("DOCUMENT");

    public static readonly SemanticModality Image = new("IMAGE");

    public static readonly SemanticModality Audio = new("AUDIO");

    public static readonly SemanticModality Video = new("VIDEO");

    public TResult Match<TResult>(Func<TResult> onDocument,
        Func<TResult> onImage,
        Func<TResult> onAudio,
        Func<TResult> onVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Document => onDocument(),
            _ when this == Image => onImage(),
            _ when this == Audio => onAudio(),
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onDocument, Action onImage, Action onAudio, Action onVideo, Action<string> otherwise)
    {
        if (this == Document) onDocument();
        else if (this == Image) onImage();
        else if (this == Audio) onAudio();
        else if (this == Video) onVideo();
        else otherwise(Value);
    }
}
