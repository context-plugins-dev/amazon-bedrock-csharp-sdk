using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeImageStandardGenerativeField>))]
public sealed class TypeImageStandardGenerativeField : OpenStringEnum<TypeImageStandardGenerativeField>
{
    private TypeImageStandardGenerativeField(string value) : base(value)
    {
    }

    public static readonly TypeImageStandardGenerativeField ImageSummary = new("IMAGE_SUMMARY");

    public static readonly TypeImageStandardGenerativeField Iab = new("IAB");

    public TResult Match<TResult>(Func<TResult> onImageSummary, Func<TResult> onIab, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ImageSummary => onImageSummary(),
            _ when this == Iab => onIab(),
            _ => otherwise(Value)
        };

    public void Match(Action onImageSummary, Action onIab, Action<string> otherwise)
    {
        if (this == ImageSummary) onImageSummary();
        else if (this == Iab) onIab();
        else otherwise(Value);
    }
}
