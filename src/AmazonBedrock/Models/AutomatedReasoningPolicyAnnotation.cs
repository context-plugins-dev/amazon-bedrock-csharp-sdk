using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyAnnotation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addType")]
    public AutomatedReasoningPolicyAddTypeAnnotation? AddType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateType")]
    public AutomatedReasoningPolicyUpdateTypeAnnotation? UpdateType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteType")]
    public AutomatedReasoningPolicyDeleteTypeAnnotation? DeleteType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addVariable")]
    public AutomatedReasoningPolicyAddVariableAnnotation? AddVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateVariable")]
    public AutomatedReasoningPolicyUpdateVariableAnnotation? UpdateVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteVariable")]
    public AutomatedReasoningPolicyDeleteVariableAnnotation? DeleteVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addRule")]
    public AutomatedReasoningPolicyAddRuleAnnotation? AddRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateRule")]
    public AutomatedReasoningPolicyUpdateRuleAnnotation? UpdateRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRule")]
    public AutomatedReasoningPolicyDeleteRuleAnnotation? DeleteRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addRuleFromNaturalLanguage")]
    public AutomatedReasoningPolicyAddRuleFromNaturalLanguageAnnotation? AddRuleFromNaturalLanguage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateFromRulesFeedback")]
    public AutomatedReasoningPolicyUpdateFromRuleFeedbackAnnotation? UpdateFromRulesFeedback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateFromScenarioFeedback")]
    public AutomatedReasoningPolicyUpdateFromScenarioFeedbackAnnotation? UpdateFromScenarioFeedback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestContent")]
    public AutomatedReasoningPolicyIngestContentAnnotation? IngestContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
