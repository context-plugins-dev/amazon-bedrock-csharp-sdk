using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceNodeInputSource
{
    /// <summary>
    /// The name of the source node that provides the input data.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the output field from the source node.
    /// </summary>
    [JsonPropertyName("outputFieldName")]
    public required string OutputFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expression used to extract data from the source.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
