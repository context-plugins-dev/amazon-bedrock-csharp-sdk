using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DeleteMemoryRecordOutput
{
    /// <summary>
    /// The identifier of the memory record that was deleted.
    /// </summary>
    [JsonPropertyName("memoryRecordId")]
    public required string MemoryRecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
