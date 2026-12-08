using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteMemoryOutput
{
    /// <summary>
    /// The unique identifier of the deleted AgentCore Memory resource.
    /// </summary>
    [JsonPropertyName("memoryId")]
    public required string MemoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the AgentCore Memory resource deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusDeleteMemoryOutput? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
