using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ImageBlockStart
{
    /// <summary>
    /// The format of the image data that will be streamed in subsequent delta events.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatImageBlockStart Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
