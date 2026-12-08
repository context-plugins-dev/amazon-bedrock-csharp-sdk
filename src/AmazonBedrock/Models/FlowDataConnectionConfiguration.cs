using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowDataConnectionConfiguration
{
    /// <summary>
    /// The name of the output in the source node that the connection begins from.
    /// </summary>
    [JsonPropertyName("sourceOutput")]
    public required string SourceOutput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the input in the target node that the connection ends at.
    /// </summary>
    [JsonPropertyName("targetInput")]
    public required string TargetInput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
