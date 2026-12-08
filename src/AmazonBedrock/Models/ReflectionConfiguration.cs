using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ReflectionConfiguration
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customReflectionConfiguration")]
    public CustomReflectionConfiguration? CustomReflectionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("episodicReflectionConfiguration")]
    public EpisodicReflectionConfiguration? EpisodicReflectionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
