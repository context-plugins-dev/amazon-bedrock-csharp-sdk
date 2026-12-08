using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OptimizePromptRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("input")]
    public required InputPrompt Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the model that you want to optimize the prompt for.
    /// </summary>
    [JsonPropertyName("targetModelId")]
    public required string TargetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
