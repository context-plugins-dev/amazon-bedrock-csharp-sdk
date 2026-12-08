using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of data source that is connected to the knowledge base to which to ingest this document.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceTypeDocumentContent>))]
public sealed class DataSourceTypeDocumentContent : OpenStringEnum<DataSourceTypeDocumentContent>
{
    private DataSourceTypeDocumentContent(string value) : base(value)
    {
    }

    public static readonly DataSourceTypeDocumentContent Custom = new("CUSTOM");

    public static readonly DataSourceTypeDocumentContent S3 = new("S3");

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
