using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CreateGuardrailVersionResponse
{
    /// <summary>
    /// The unique identifier of the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailId")]
    public required string GuardrailId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of the version of the guardrail.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
