using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OrchestrationConfiguration
{
    [JsonPropertyName("queryTransformationConfiguration")]
    public required QueryTransformationConfiguration QueryTransformationConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
