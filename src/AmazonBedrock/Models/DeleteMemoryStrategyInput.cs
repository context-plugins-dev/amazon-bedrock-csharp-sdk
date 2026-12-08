using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DeleteMemoryStrategyInput
{
    /// <summary>
    /// The unique identifier of the memory strategy to delete.
    /// </summary>
    [JsonPropertyName("memoryStrategyId")]
    public required string MemoryStrategyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
