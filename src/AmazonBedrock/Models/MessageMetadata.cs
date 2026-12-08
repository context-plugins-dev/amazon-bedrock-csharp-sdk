using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MessageMetadata
{
    /// <summary>
    /// The identifier of the event associated with this message.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The position of this message within that event’s ordered list of messages.
    /// </summary>
    [JsonPropertyName("messageIndex")]
    public required int MessageIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
