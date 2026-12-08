using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record LoopIncompatibleNodeTypeFlowValidationDetails
{
    /// <summary>
    /// The Loop container node that contains an incompatible node.
    /// </summary>
    [JsonPropertyName("node")]
    public required string Node
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The node type of the incompatible node in the DoWhile loop. Some node types, like a condition node, aren't allowed in a DoWhile loop.
    /// </summary>
    [JsonPropertyName("incompatibleNodeType")]
    public required IncompatibleNodeType IncompatibleNodeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The node that's incompatible in the DoWhile loop.
    /// </summary>
    [JsonPropertyName("incompatibleNodeName")]
    public required string IncompatibleNodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
