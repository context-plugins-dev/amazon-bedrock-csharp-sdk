using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContentDeltaEvent
{
    /// <summary>
    /// The standard output content from the command execution. This field contains the incremental output written to stdout by the executing command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stdout")]
    public string? Stdout { get; init; }

    /// <summary>
    /// The standard error content from the command execution. This field contains the incremental output written to stderr by the executing command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stderr")]
    public string? Stderr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
