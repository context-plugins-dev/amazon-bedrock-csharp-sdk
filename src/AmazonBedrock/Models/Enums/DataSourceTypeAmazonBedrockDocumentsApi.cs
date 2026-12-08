using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of data source connected to the knowledge base that contains the document.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceTypeAmazonBedrockDocumentsApi>))]
public sealed class DataSourceTypeAmazonBedrockDocumentsApi : OpenStringEnum<DataSourceTypeAmazonBedrockDocumentsApi>
{
    private DataSourceTypeAmazonBedrockDocumentsApi(string value) : base(value)
    {
    }

    public static readonly DataSourceTypeAmazonBedrockDocumentsApi Custom = new("CUSTOM");

    public static readonly DataSourceTypeAmazonBedrockDocumentsApi S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onCustom, Func<TResult> onS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action onS3, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
