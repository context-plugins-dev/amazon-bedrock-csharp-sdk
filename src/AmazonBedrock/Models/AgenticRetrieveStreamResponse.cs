using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveStreamResponse
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("stream")]
    public required AgenticRetrieveStreamResponseOutput Stream
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
