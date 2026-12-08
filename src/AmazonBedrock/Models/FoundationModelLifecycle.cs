using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FoundationModelLifecycle
{
    /// <summary>
    /// Specifies whether a model version is available (ACTIVE) or deprecated (LEGACY.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockFoundationModelsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Launch time when the model first becomes available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startOfLifeTime")]
    public DateTimeOffset? StartOfLifeTime { get; init; }

    /// <summary>
    /// Time when the model is no longer available for use
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endOfLifeTime")]
    public DateTimeOffset? EndOfLifeTime { get; init; }

    /// <summary>
    /// Time when the model enters legacy state. Models in legacy state can still be used, but users should plan to transition to an Active model before the end of life time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("legacyTime")]
    public DateTimeOffset? LegacyTime { get; init; }

    /// <summary>
    /// Public extended access portion of the legacy period, when users should expect higher pricing
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicExtendedAccessTime")]
    public DateTimeOffset? PublicExtendedAccessTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
