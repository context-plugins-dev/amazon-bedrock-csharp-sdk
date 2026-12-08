using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MultipleLoopInputNodesFlowValidationDetails
{
    /// <summary>
    /// The DoWhile loop in a flow that contains multiple LoopInput nodes.
    /// </summary>
    [JsonPropertyName("loopNode")]
    public required string LoopNode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
