using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Level of detail for streamed content.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LevelAmazonBedrockMemoriesApi>))]
public sealed class LevelAmazonBedrockMemoriesApi : OpenStringEnum<LevelAmazonBedrockMemoriesApi>
{
    private LevelAmazonBedrockMemoriesApi(string value) : base(value)
    {
    }

    public static readonly LevelAmazonBedrockMemoriesApi MetadataOnly = new("METADATA_ONLY");

    public static readonly LevelAmazonBedrockMemoriesApi FullContent = new("FULL_CONTENT");

    public TResult Match<TResult>(Func<TResult> onMetadataOnly,
        Func<TResult> onFullContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetadataOnly => onMetadataOnly(),
            _ when this == FullContent => onFullContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetadataOnly, Action onFullContent, Action<string> otherwise)
    {
        if (this == MetadataOnly) onMetadataOnly();
        else if (this == FullContent) onFullContent();
        else otherwise(Value);
    }
}
