using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveMemoryRetrieveDetails
{
    [JsonPropertyName("inputQuery")]
    public required AgenticRetrieveMessageContent InputQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the AgentCore Memory resource retrieved from.
    /// </summary>
    [JsonPropertyName("memoryId")]
    public required string MemoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace prefix retrieved from, as supplied in the request. This field is present when the request specified namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The parent namespace retrieved from hierarchically, as supplied in the request. This field is present when the request specified namespacePath.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespacePath")]
    public string? NamespacePath { get; init; }

    /// <summary>
    /// The extraction strategy that restricted retrieval, if the request specified one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategyId")]
    public string? StrategyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
