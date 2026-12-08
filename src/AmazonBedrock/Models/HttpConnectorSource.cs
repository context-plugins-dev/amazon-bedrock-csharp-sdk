using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HttpConnectorSource
{
    /// <summary>
    /// The identifier for the HTTP connector integration.
    /// </summary>
    [JsonPropertyName("connectorId")]
    public required string ConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
