using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MissingNodeConfigurationFlowValidationDetails
{
    /// <summary>
    /// The name of the node missing a required configuration.
    /// </summary>
    [JsonPropertyName("node")]
    public required string Node
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
