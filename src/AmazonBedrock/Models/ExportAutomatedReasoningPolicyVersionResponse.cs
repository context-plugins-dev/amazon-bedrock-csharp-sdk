using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExportAutomatedReasoningPolicyVersionResponse
{
    [JsonPropertyName("policyDefinition")]
    public required AutomatedReasoningPolicyDefinition PolicyDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
