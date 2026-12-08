using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of document to rerank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRerankDocument>))]
public sealed class TypeRerankDocument : OpenStringEnum<TypeRerankDocument>
{
    private TypeRerankDocument(string value) : base(value)
    {
    }

    public static readonly TypeRerankDocument Text = new("TEXT");

    public static readonly TypeRerankDocument Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onJson, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
