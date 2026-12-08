using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ServerDefinition
{
    /// <summary>
    /// The schema version of the MCP server configuration. The schema version identifies the format of the server definition content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaVersion")]
    public string? SchemaVersion { get; init; }

    /// <summary>
    /// The inline content of the server definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineContent")]
    public string? InlineContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
