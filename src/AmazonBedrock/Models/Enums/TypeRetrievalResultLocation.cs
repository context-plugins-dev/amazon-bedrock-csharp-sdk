using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of data source location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRetrievalResultLocation>))]
public sealed class TypeRetrievalResultLocation : OpenStringEnum<TypeRetrievalResultLocation>
{
    private TypeRetrievalResultLocation(string value) : base(value)
    {
    }

    public static readonly TypeRetrievalResultLocation S3 = new("S3");

    public static readonly TypeRetrievalResultLocation Web = new("WEB");

    public static readonly TypeRetrievalResultLocation Confluence = new("CONFLUENCE");

    public static readonly TypeRetrievalResultLocation Salesforce = new("SALESFORCE");

    public static readonly TypeRetrievalResultLocation Sharepoint = new("SHAREPOINT");

    public static readonly TypeRetrievalResultLocation Custom = new("CUSTOM");

    public static readonly TypeRetrievalResultLocation Kendra = new("KENDRA");

    public static readonly TypeRetrievalResultLocation Sql = new("SQL");

    public static readonly TypeRetrievalResultLocation Onedrive = new("ONEDRIVE");

    public static readonly TypeRetrievalResultLocation Googledrive = new("GOOGLEDRIVE");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onWeb,
        Func<TResult> onConfluence,
        Func<TResult> onSalesforce,
        Func<TResult> onSharepoint,
        Func<TResult> onCustom,
        Func<TResult> onKendra,
        Func<TResult> onSql,
        Func<TResult> onOnedrive,
        Func<TResult> onGoogledrive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == Web => onWeb(),
            _ when this == Confluence => onConfluence(),
            _ when this == Salesforce => onSalesforce(),
            _ when this == Sharepoint => onSharepoint(),
            _ when this == Custom => onCustom(),
            _ when this == Kendra => onKendra(),
            _ when this == Sql => onSql(),
            _ when this == Onedrive => onOnedrive(),
            _ when this == Googledrive => onGoogledrive(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3,
        Action onWeb,
        Action onConfluence,
        Action onSalesforce,
        Action onSharepoint,
        Action onCustom,
        Action onKendra,
        Action onSql,
        Action onOnedrive,
        Action onGoogledrive,
        Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == Web) onWeb();
        else if (this == Confluence) onConfluence();
        else if (this == Salesforce) onSalesforce();
        else if (this == Sharepoint) onSharepoint();
        else if (this == Custom) onCustom();
        else if (this == Kendra) onKendra();
        else if (this == Sql) onSql();
        else if (this == Onedrive) onOnedrive();
        else if (this == Googledrive) onGoogledrive();
        else otherwise(Value);
    }
}
