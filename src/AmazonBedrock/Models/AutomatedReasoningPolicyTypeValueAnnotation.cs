using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyTypeValueAnnotation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addTypeValue")]
    public AutomatedReasoningPolicyAddTypeValue? AddTypeValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateTypeValue")]
    public AutomatedReasoningPolicyUpdateTypeValue? UpdateTypeValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteTypeValue")]
    public AutomatedReasoningPolicyDeleteTypeValue? DeleteTypeValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
