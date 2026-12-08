using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format of a document, or its extension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatDocumentBlock>))]
public sealed class FormatDocumentBlock : OpenStringEnum<FormatDocumentBlock>
{
    private FormatDocumentBlock(string value) : base(value)
    {
    }

    public static readonly FormatDocumentBlock Pdf = new("pdf");

    public static readonly FormatDocumentBlock Csv = new("csv");

    public static readonly FormatDocumentBlock Doc = new("doc");

    public static readonly FormatDocumentBlock Docx = new("docx");

    public static readonly FormatDocumentBlock Xls = new("xls");

    public static readonly FormatDocumentBlock Xlsx = new("xlsx");

    public static readonly FormatDocumentBlock Html = new("html");

    public static readonly FormatDocumentBlock Txt = new("txt");

    public static readonly FormatDocumentBlock Md = new("md");

    public TResult Match<TResult>(Func<TResult> onPdf,
        Func<TResult> onCsv,
        Func<TResult> onDoc,
        Func<TResult> onDocx,
        Func<TResult> onXls,
        Func<TResult> onXlsx,
        Func<TResult> onHtml,
        Func<TResult> onTxt,
        Func<TResult> onMd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Csv => onCsv(),
            _ when this == Doc => onDoc(),
            _ when this == Docx => onDocx(),
            _ when this == Xls => onXls(),
            _ when this == Xlsx => onXlsx(),
            _ when this == Html => onHtml(),
            _ when this == Txt => onTxt(),
            _ when this == Md => onMd(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf,
        Action onCsv,
        Action onDoc,
        Action onDocx,
        Action onXls,
        Action onXlsx,
        Action onHtml,
        Action onTxt,
        Action onMd,
        Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Csv) onCsv();
        else if (this == Doc) onDoc();
        else if (this == Docx) onDocx();
        else if (this == Xls) onXls();
        else if (this == Xlsx) onXlsx();
        else if (this == Html) onHtml();
        else if (this == Txt) onTxt();
        else if (this == Md) onMd();
        else otherwise(Value);
    }
}
