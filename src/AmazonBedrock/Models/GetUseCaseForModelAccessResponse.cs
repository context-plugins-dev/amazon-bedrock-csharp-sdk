using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetUseCaseForModelAccessResponse
{
    /// <summary>
    /// Get customer profile Response.
    /// </summary>
    [JsonPropertyName("formData")]
    public required string FormData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
