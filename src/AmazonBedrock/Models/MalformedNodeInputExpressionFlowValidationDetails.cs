using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MalformedNodeInputExpressionFlowValidationDetails
{
    /// <summary>
    /// The name of the node containing the malformed input expression.
    /// </summary>
    [JsonPropertyName("node")]
    public required string Node
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the input with the malformed expression.
    /// </summary>
    [JsonPropertyName("input")]
    public required string Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message describing why the input expression is malformed.
    /// </summary>
    [JsonPropertyName("cause")]
    public required string Cause
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
