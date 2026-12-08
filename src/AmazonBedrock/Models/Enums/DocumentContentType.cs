using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The content type of the source document (e.g., text/plain, application/pdf).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DocumentContentType>))]
public sealed class DocumentContentType : OpenStringEnum<DocumentContentType>
{
    private DocumentContentType(string value) : base(value)
    {
    }

    public static readonly DocumentContentType Pdf = new("pdf");

    public static readonly DocumentContentType Txt = new("txt");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<TResult> onTxt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Txt => onTxt(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action onTxt, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Txt) onTxt();
        else otherwise(Value);
    }
}
