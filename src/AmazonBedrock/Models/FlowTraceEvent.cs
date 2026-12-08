using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceEvent
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("trace")]
    public required FlowTrace Trace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
