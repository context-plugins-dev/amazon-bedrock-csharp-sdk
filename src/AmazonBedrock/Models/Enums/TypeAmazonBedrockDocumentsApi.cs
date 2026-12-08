using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of inline content to define.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockDocumentsApi>))]
public sealed class TypeAmazonBedrockDocumentsApi : OpenStringEnum<TypeAmazonBedrockDocumentsApi>
{
    private TypeAmazonBedrockDocumentsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockDocumentsApi Byte = new("BYTE");

    public static readonly TypeAmazonBedrockDocumentsApi Text = new("TEXT");

    public TResult Match<TResult>(Func<TResult> onByte, Func<TResult> onText, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Byte => onByte(),
            _ when this == Text => onText(),
            _ => otherwise(Value)
        };

    public void Match(Action onByte, Action onText, Action<string> otherwise)
    {
        if (this == Byte) onByte();
        else if (this == Text) onText();
        else otherwise(Value);
    }
}
