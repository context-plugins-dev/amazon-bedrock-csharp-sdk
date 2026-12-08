using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of resource content.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeResourceContent>))]
public sealed class TypeResourceContent : OpenStringEnum<TypeResourceContent>
{
    private TypeResourceContent(string value) : base(value)
    {
    }

    public static readonly TypeResourceContent Text = new("text");

    public static readonly TypeResourceContent Blob = new("blob");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onBlob, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Blob => onBlob(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onBlob, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Blob) onBlob();
        else otherwise(Value);
    }
}
