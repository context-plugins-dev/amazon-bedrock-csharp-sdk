using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record InputImage
{
    /// <summary>
    /// The format of the input image. Supported formats include png, gif, jpeg, and webp.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatInputImage Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The base64-encoded image data for inline image content. Maximum size is 5MB.
    /// </summary>
    [JsonPropertyName("inlineContent")]
    public required string InlineContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
