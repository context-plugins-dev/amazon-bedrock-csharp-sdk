using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CreateGuardrailResponse
{
    /// <summary>
    /// The unique identifier of the guardrail that was created.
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
    /// The version of the guardrail that was created. This value will always be DRAFT.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the guardrail was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
