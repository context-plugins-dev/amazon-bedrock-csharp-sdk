using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CyclicConnectionFlowValidationDetails
{
    /// <summary>
    /// The name of the connection that causes the cycle in the flow.
    /// </summary>
    [JsonPropertyName("connection")]
    public required string Connection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
