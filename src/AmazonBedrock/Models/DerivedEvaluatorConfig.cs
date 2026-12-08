using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DerivedEvaluatorConfig
{
    /// <summary>
    /// The identifier of the base evaluator whose logic to run (a Builtin.* or ThirdParty.* evaluator).
    /// </summary>
    [JsonPropertyName("baseEvaluatorId")]
    public required string BaseEvaluatorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required BedrockAgentcoreControlEvaluatorModelConfig ModelConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
