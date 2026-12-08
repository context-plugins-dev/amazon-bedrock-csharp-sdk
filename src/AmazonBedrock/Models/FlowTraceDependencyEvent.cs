using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceDependencyEvent
{
    /// <summary>
    /// The name of the node that generated the dependency trace.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the dependency trace was generated.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("traceElements")]
    public required TraceElements TraceElements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
