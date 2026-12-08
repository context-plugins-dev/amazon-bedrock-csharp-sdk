using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PromptFlowNodeResourceConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the prompt from Prompt management.
    /// </summary>
    [JsonPropertyName("promptArn")]
    public required string PromptArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
