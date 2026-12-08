using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConnectorSource
{
    /// <summary>
    /// The identifier for the connector integration (for example, bedrock-knowledge-bases).
    /// </summary>
    [JsonPropertyName("connectorId")]
    public required string ConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the connector to use (for example, 1.1.0). If you don't specify a version, the service uses the latest available version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
