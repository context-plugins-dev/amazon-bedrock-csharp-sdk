using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockBlueprintsApi>))]
public sealed class TypeAmazonBedrockBlueprintsApi : OpenStringEnum<TypeAmazonBedrockBlueprintsApi>
{
    private TypeAmazonBedrockBlueprintsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockBlueprintsApi Document = new("DOCUMENT");

    public static readonly TypeAmazonBedrockBlueprintsApi Image = new("IMAGE");

    public static readonly TypeAmazonBedrockBlueprintsApi Audio = new("AUDIO");

    public static readonly TypeAmazonBedrockBlueprintsApi Video = new("VIDEO");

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
