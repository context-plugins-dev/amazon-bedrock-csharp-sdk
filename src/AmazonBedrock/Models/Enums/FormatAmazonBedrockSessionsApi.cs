using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The image format for the screenshot. Defaults to PNG.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatAmazonBedrockSessionsApi>))]
public sealed class FormatAmazonBedrockSessionsApi : OpenStringEnum<FormatAmazonBedrockSessionsApi>
{
    private FormatAmazonBedrockSessionsApi(string value) : base(value)
    {
    }

    public static readonly FormatAmazonBedrockSessionsApi Png = new("PNG");

    public TResult Match<TResult>(Func<TResult> onPng, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Png => onPng(),
            _ => otherwise(Value)
        };

    public void Match(Action onPng, Action<string> otherwise)
    {
        if (this == Png) onPng();
        else otherwise(Value);
    }
}
