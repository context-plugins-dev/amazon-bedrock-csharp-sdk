using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgentsAgentAliasesSessionsSessionIdTextRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionState")]
    public SessionState? SessionState { get; init; }

    /// <summary>
    /// Specifies whether to end the session with the agent or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endSession")]
    public bool? EndSession { get; init; }

    /// <summary>
    /// Specifies whether to turn on the trace or not to track the agent's reasoning process. For more information, see Trace enablement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTrace")]
    public bool? EnableTrace { get; init; }

    /// <summary>
    /// The prompt text to send the agent. If you include returnControlInvocationResults in the sessionState field, the inputText field will be ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputText")]
    public string? InputText { get; init; }

    /// <summary>
    /// The unique identifier of the agent memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryId")]
    public string? MemoryId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockModelConfigurations")]
    public BedrockModelConfigurations? BedrockModelConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamingConfigurations")]
    public StreamingConfigurations? StreamingConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptCreationConfigurations")]
    public PromptCreationConfigurations? PromptCreationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
