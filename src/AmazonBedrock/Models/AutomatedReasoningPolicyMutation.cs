using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyMutation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addType")]
    public AutomatedReasoningPolicyAddTypeMutation? AddType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateType")]
    public AutomatedReasoningPolicyUpdateTypeMutation? UpdateType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteType")]
    public AutomatedReasoningPolicyDeleteTypeMutation? DeleteType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addVariable")]
    public AutomatedReasoningPolicyAddVariableMutation? AddVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateVariable")]
    public AutomatedReasoningPolicyUpdateVariableMutation? UpdateVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteVariable")]
    public AutomatedReasoningPolicyDeleteVariableMutation? DeleteVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addRule")]
    public AutomatedReasoningPolicyAddRuleMutation? AddRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateRule")]
    public AutomatedReasoningPolicyUpdateRuleMutation? UpdateRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRule")]
    public AutomatedReasoningPolicyDeleteRuleMutation? DeleteRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
