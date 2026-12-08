using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdateGuardrailResponse
{
    /// <summary>
    /// The unique identifier of the guardrail
    /// </summary>
    [JsonPropertyName("guardrailId")]
    public required string GuardrailId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailArn")]
    public required string GuardrailArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the guardrail.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time at which the guardrail was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
