using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format of the input data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3InputFormat>))]
public sealed class S3InputFormat : OpenStringEnum<S3InputFormat>
{
    private S3InputFormat(string value) : base(value)
    {
    }

    public static readonly S3InputFormat Jsonl = new("JSONL");

    public TResult Match<TResult>(Func<TResult> onJsonl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Jsonl => onJsonl(),
            _ => otherwise(Value)
        };

    public void Match(Action onJsonl, Action<string> otherwise)
    {
        if (this == Jsonl) onJsonl();
        else otherwise(Value);
    }
}
