using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAutomatedReasoningSatisfiableFinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("translation")]
    public GuardrailAutomatedReasoningTranslation? Translation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claimsTrueScenario")]
    public GuardrailAutomatedReasoningScenario? ClaimsTrueScenario { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claimsFalseScenario")]
    public GuardrailAutomatedReasoningScenario? ClaimsFalseScenario { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicWarning")]
    public GuardrailAutomatedReasoningLogicWarning? LogicWarning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
