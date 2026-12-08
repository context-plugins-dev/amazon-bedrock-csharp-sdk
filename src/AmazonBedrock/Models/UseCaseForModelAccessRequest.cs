using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UseCaseForModelAccessRequest
{
    /// <summary>
    /// Put customer profile Request.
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
