using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetMemoryOutput
{
    [JsonPropertyName("memory")]
    public required BedrockAgentcoreControlMemoryAmazonBedrockOperationsApi Memory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
