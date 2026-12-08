using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RetrievalFlowNodeConfiguration
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("serviceConfiguration")]
    public required RetrievalFlowNodeServiceConfiguration ServiceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
