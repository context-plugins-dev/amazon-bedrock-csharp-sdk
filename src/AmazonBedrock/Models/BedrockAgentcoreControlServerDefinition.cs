using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlServerDefinition
{
    /// <summary>
    /// The schema version of the server definition based on the MCP protocol specification. If not specified, the version is auto-detected from the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaVersion")]
    public string? SchemaVersion { get; init; }

    /// <summary>
    /// The JSON content containing the MCP server definition, conforming to the MCP protocol specification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineContent")]
    public string? InlineContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
