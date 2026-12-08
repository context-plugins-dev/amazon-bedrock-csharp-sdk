using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeDocumentOutputTextFormat>))]
public sealed class TypeDocumentOutputTextFormat : OpenStringEnum<TypeDocumentOutputTextFormat>
{
    private TypeDocumentOutputTextFormat(string value) : base(value)
    {
    }

    public static readonly TypeDocumentOutputTextFormat PlainText = new("PLAIN_TEXT");

    public static readonly TypeDocumentOutputTextFormat Markdown = new("MARKDOWN");

    public static readonly TypeDocumentOutputTextFormat Html = new("HTML");

    public static readonly TypeDocumentOutputTextFormat Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onPlainText,
        Func<TResult> onMarkdown,
        Func<TResult> onHtml,
        Func<TResult> onCsv,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PlainText => onPlainText(),
            _ when this == Markdown => onMarkdown(),
            _ when this == Html => onHtml(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlainText, Action onMarkdown, Action onHtml, Action onCsv, Action<string> otherwise)
    {
        if (this == PlainText) onPlainText();
        else if (this == Markdown) onMarkdown();
        else if (this == Html) onHtml();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
