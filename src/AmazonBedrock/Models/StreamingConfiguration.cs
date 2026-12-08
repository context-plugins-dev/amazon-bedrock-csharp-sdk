using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StreamingConfiguration
{
    /// <summary>
    /// Indicates whether response streaming is enabled for the gateway. When set to true, the gateway streams responses from targets back to the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableResponseStreaming")]
    public bool? EnableResponseStreaming { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
