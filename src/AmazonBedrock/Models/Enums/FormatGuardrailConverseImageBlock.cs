using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The format details for the image type of the guardrail converse image block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatGuardrailConverseImageBlock>))]
public sealed class FormatGuardrailConverseImageBlock : OpenStringEnum<FormatGuardrailConverseImageBlock>
{
    private FormatGuardrailConverseImageBlock(string value) : base(value)
    {
    }

    public static readonly FormatGuardrailConverseImageBlock Png = new("png");

    public static readonly FormatGuardrailConverseImageBlock Jpeg = new("jpeg");

    public TResult Match<TResult>(Func<TResult> onPng, Func<TResult> onJpeg, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Png => onPng(),
            _ when this == Jpeg => onJpeg(),
            _ => otherwise(Value)
        };

    public void Match(Action onPng, Action onJpeg, Action<string> otherwise)
    {
        if (this == Png) onPng();
        else if (this == Jpeg) onJpeg();
        else otherwise(Value);
    }
}
