using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ResourceConfiguration
{
    /// <summary>
    /// The minimum amount of memory, in mebibytes, to allocate to the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("minimumMemoryInMiB")]
    public required int MinimumMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
