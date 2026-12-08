using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source type of the files to attach.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeFileSource>))]
public sealed class SourceTypeFileSource : OpenStringEnum<SourceTypeFileSource>
{
    private SourceTypeFileSource(string value) : base(value)
    {
    }

    public static readonly SourceTypeFileSource S3 = new("S3");

    public static readonly SourceTypeFileSource ByteContent = new("BYTE_CONTENT");

    public TResult Match<TResult>(Func<TResult> onS3, Func<TResult> onByteContent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == ByteContent => onByteContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action onByteContent, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == ByteContent) onByteContent();
        else otherwise(Value);
    }
}
