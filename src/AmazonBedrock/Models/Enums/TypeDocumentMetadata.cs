using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the source source from which to add metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDocumentMetadata>))]
public sealed class TypeDocumentMetadata : OpenStringEnum<TypeDocumentMetadata>
{
    private TypeDocumentMetadata(string value) : base(value)
    {
    }

    public static readonly TypeDocumentMetadata InLineAttribute = new("IN_LINE_ATTRIBUTE");

    public static readonly TypeDocumentMetadata S3Location = new("S3_LOCATION");

    public TResult Match<TResult>(Func<TResult> onInLineAttribute,
        Func<TResult> onS3Location,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InLineAttribute => onInLineAttribute(),
            _ when this == S3Location => onS3Location(),
            _ => otherwise(Value)
        };

    public void Match(Action onInLineAttribute, Action onS3Location, Action<string> otherwise)
    {
        if (this == InLineAttribute) onInLineAttribute();
        else if (this == S3Location) onS3Location();
        else otherwise(Value);
    }
}
