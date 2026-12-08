using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailChecksSensitiveInformationEntityConfig
{
    /// <summary>
    /// The PII entity type to detect.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeGuardrailChecksSensitiveInformationEntityConfig Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
