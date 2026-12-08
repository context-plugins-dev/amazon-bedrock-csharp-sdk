using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UnknownNodeOutputFlowValidationDetails
{
    /// <summary>
    /// The name of the node with the unknown output.
    /// </summary>
    [JsonPropertyName("node")]
    public required string Node
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the unknown output.
    /// </summary>
    [JsonPropertyName("output")]
    public required string Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
