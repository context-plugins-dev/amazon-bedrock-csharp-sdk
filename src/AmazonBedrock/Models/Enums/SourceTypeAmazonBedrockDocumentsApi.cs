using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source of the data to ingest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeAmazonBedrockDocumentsApi>))]
public sealed class SourceTypeAmazonBedrockDocumentsApi : OpenStringEnum<SourceTypeAmazonBedrockDocumentsApi>
{
    private SourceTypeAmazonBedrockDocumentsApi(string value) : base(value)
    {
    }

    public static readonly SourceTypeAmazonBedrockDocumentsApi InLine = new("IN_LINE");

    public static readonly SourceTypeAmazonBedrockDocumentsApi S3Location = new("S3_LOCATION");

    public TResult Match<TResult>(Func<TResult> onInLine,
        Func<TResult> onS3Location,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InLine => onInLine(),
            _ when this == S3Location => onS3Location(),
            _ => otherwise(Value)
        };

    public void Match(Action onInLine, Action onS3Location, Action<string> otherwise)
    {
        if (this == InLine) onInLine();
        else if (this == S3Location) onS3Location();
        else otherwise(Value);
    }
}
