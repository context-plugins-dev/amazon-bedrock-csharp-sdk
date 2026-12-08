using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionConfig
{
    /// <summary>
    /// The number of minutes of inactivity after which an agent session is considered complete and ready for evaluation. Default is 15 minutes.
    /// </summary>
    [JsonPropertyName("sessionTimeoutMinutes")]
    public required int SessionTimeoutMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
