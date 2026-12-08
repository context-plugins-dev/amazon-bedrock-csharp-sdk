using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Certificate
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("location")]
    public required CertificateLocation Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
