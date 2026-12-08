using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemorySessionSummary
{
    /// <summary>
    /// The unique identifier of the memory where the session summary is stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryId")]
    public string? MemoryId { get; init; }

    /// <summary>
    /// The identifier for this session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; init; }

    /// <summary>
    /// The start time for this session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionStartTime")]
    public DateTimeOffset? SessionStartTime { get; init; }

    /// <summary>
    /// The time when the memory duration for the session is set to end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionExpiryTime")]
    public DateTimeOffset? SessionExpiryTime { get; init; }

    /// <summary>
    /// The summarized text for this session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaryText")]
    public string? SummaryText { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
