using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeDocumentExtractionGranularity>))]
public sealed class TypeDocumentExtractionGranularity : OpenStringEnum<TypeDocumentExtractionGranularity>
{
    private TypeDocumentExtractionGranularity(string value) : base(value)
    {
    }

    public static readonly TypeDocumentExtractionGranularity Document = new("DOCUMENT");

    public static readonly TypeDocumentExtractionGranularity Page = new("PAGE");

    public static readonly TypeDocumentExtractionGranularity Element = new("ELEMENT");

    public static readonly TypeDocumentExtractionGranularity Word = new("WORD");

    public static readonly TypeDocumentExtractionGranularity Line = new("LINE");

    public TResult Match<TResult>(Func<TResult> onDocument,
        Func<TResult> onPage,
        Func<TResult> onElement,
        Func<TResult> onWord,
        Func<TResult> onLine,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Document => onDocument(),
            _ when this == Page => onPage(),
            _ when this == Element => onElement(),
            _ when this == Word => onWord(),
            _ when this == Line => onLine(),
            _ => otherwise(Value)
        };

    public void Match(Action onDocument,
        Action onPage,
        Action onElement,
        Action onWord,
        Action onLine,
        Action<string> otherwise)
    {
        if (this == Document) onDocument();
        else if (this == Page) onPage();
        else if (this == Element) onElement();
        else if (this == Word) onWord();
        else if (this == Line) onLine();
        else otherwise(Value);
    }
}
