using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DocumentOutputFormat
{
    [JsonPropertyName("textFormat")]
    public required DocumentOutputTextFormat TextFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("additionalFileFormat")]
    public required DocumentOutputAdditionalFileFormat AdditionalFileFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
