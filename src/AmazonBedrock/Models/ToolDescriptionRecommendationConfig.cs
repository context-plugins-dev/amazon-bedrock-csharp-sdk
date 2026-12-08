using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ToolDescriptionRecommendationConfig
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("toolDescription")]
    public required ToolDescriptionSource ToolDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("agentTraces")]
    public required AgentTracesConfig AgentTraces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
