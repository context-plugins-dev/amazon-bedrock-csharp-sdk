using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailPiiEntityFilter
{
    /// <summary>
    /// The PII entity filter match.
    /// </summary>
    [JsonPropertyName("match")]
    public required string Match
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The PII entity filter type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeGuardrailPiiEntityFilter Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The PII entity filter action.
    /// </summary>
    [JsonPropertyName("action")]
    public required ActionGuardrailPiiEntityFilter Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether personally identifiable information (PII) that breaches the guardrail configuration is detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detected")]
    public bool? Detected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
