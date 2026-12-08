using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record QueryGenerationInput
{
    /// <summary>
    /// The type of the query.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "TEXT";

    /// <summary>
    /// The text of the query.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
