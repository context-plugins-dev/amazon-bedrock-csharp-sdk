using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetResourceApiKeyResponse
{
    /// <summary>
    /// The API key associated with the resource requested.
    /// </summary>
    [JsonPropertyName("apiKey")]
    public required string ApiKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
