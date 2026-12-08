using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RftHyperParameters
{
    /// <summary>
    /// Number of training epochs to run during reinforcement fine-tuning. Higher values may improve performance but increase training time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epochCount")]
    public int? EpochCount { get; init; }

    /// <summary>
    /// Number of training samples processed in each batch during reinforcement fine-tuning (RFT) training. Larger batches may improve training stability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchSize")]
    public int? BatchSize { get; init; }

    /// <summary>
    /// Learning rate for the reinforcement fine-tuning. Controls how quickly the model adapts to reward signals.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("learningRate")]
    public double? LearningRate { get; init; }

    /// <summary>
    /// Maximum length of input prompts during RFT training, measured in tokens. Longer prompts allow more context but increase memory usage and training-time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPromptLength")]
    public int? MaxPromptLength { get; init; }

    /// <summary>
    /// Number of response samples generated per prompt during RFT training. More samples provide better reward signal estimation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingSamplePerPrompt")]
    public int? TrainingSamplePerPrompt { get; init; }

    /// <summary>
    /// Maximum number of tokens the model can generate in response to each prompt during RFT training.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceMaxTokens")]
    public int? InferenceMaxTokens { get; init; }

    /// <summary>
    /// Level of reasoning effort applied during RFT training. Higher values may improve response quality but increase training time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasoningEffort")]
    public ReasoningEffort? ReasoningEffort { get; init; }

    /// <summary>
    /// Interval between evaluation runs during RFT training, measured in training steps. More frequent evaluation provides better monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evalInterval")]
    public int? EvalInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
