using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The output format for the content. You can specify one of the following values: RAW Returns the original document, or the selected image if you specify mediaId. EXTRACTED Returns parsed document text as JSON. If you omit this parameter, the default is RAW. You can't use EXTRACTED with mediaId.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormatAmazonBedrockOperationsApi>))]
public sealed class OutputFormatAmazonBedrockOperationsApi : OpenStringEnum<OutputFormatAmazonBedrockOperationsApi>
{
    private OutputFormatAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly OutputFormatAmazonBedrockOperationsApi Raw = new("RAW");

    public static readonly OutputFormatAmazonBedrockOperationsApi Extracted = new("EXTRACTED");

    public TResult Match<TResult>(Func<TResult> onRaw, Func<TResult> onExtracted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == Extracted => onExtracted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onExtracted, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == Extracted) onExtracted();
        else otherwise(Value);
    }
}
