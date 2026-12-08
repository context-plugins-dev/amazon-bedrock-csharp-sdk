using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MismatchedNodeOutputTypeFlowValidationDetails
{
    /// <summary>
    /// The name of the node containing the output with the mismatched data type.
    /// </summary>
    [JsonPropertyName("node")]
    public required string Node
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the output with the mismatched data type.
    /// </summary>
    [JsonPropertyName("output")]
    public required string Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected data type for the node output.
    /// </summary>
    [JsonPropertyName("expectedType")]
    public required ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails ExpectedType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
