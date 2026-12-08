using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RerankSource
{
    /// <summary>
    /// The type of the source.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "INLINE";

    [JsonPropertyName("inlineDocumentSource")]
    public required RerankDocument InlineDocumentSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
