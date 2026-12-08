using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DeleteEventOutput
{
    /// <summary>
    /// The identifier of the event that was deleted.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
