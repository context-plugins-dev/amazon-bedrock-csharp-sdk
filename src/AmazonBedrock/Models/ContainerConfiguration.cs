using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ContainerConfiguration
{
    /// <summary>
    /// The ECR URI of the container.
    /// </summary>
    [JsonPropertyName("containerUri")]
    public required string ContainerUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
