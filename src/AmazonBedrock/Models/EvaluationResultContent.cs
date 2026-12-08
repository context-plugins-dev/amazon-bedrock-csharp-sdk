using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationResultContent
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluator used to generate this result. For custom evaluators, this is the full ARN; for built-in evaluators, this follows the pattern Builtin.{EvaluatorName}.
    /// </summary>
    [JsonPropertyName("evaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the evaluator that produced this result. This matches the evaluatorId provided in the evaluation request and can be used to identify which evaluator generated specific results.
    /// </summary>
    [JsonPropertyName("evaluatorId")]
    public required string EvaluatorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The human-readable name of the evaluator used for this evaluation. For built-in evaluators, this is the descriptive name (e.g., "Helpfulness", "Correctness"); for custom evaluators, this is the user-defined name.
    /// </summary>
    [JsonPropertyName("evaluatorName")]
    public required string EvaluatorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dimension that this result scores. This field is set only on results produced by an evaluator that uses a multi-dimensional rating scale, where each dimension is scored independently. For evaluators with a single rating scale, this field is absent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationDimensionName")]
    public string? EvaluationDimensionName { get; init; }

    /// <summary>
    /// The detailed explanation provided by the evaluator describing the reasoning behind the assigned score. This qualitative feedback helps understand why specific ratings were given and provides actionable insights for improvement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("explanation")]
    public string? Explanation { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("context")]
    public required Context Context
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The numerical score assigned by the evaluator according to its configured rating scale. For numerical scales, this is a decimal value within the defined range. This field is not allowed for categorical scales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public double? Value { get; init; }

    /// <summary>
    /// The categorical label assigned by the evaluator when using a categorical rating scale. This provides a human-readable description of the evaluation result (e.g., "Excellent", "Good", "Poor") corresponding to the numerical value. For numerical scales, this field is optional and provides a natural language explanation of what the value means (e.g., value 0.5 = "Somewhat Helpful").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenUsage")]
    public BedrockAgentcoreTokenUsage? TokenUsage { get; init; }

    /// <summary>
    /// The error message describing what went wrong if the evaluation failed. Provides detailed information about evaluation failures to help diagnose and resolve issues with evaluator configuration or input data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// The error code indicating the type of failure that occurred during evaluation. Used to programmatically identify and handle different categories of evaluation errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// The list of reference input field names that were provided but not used by the evaluator. Helps identify which ground truth data was not consumed during evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoredReferenceInputFields")]
    public IReadOnlyList<string>? IgnoredReferenceInputFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationResultContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvaluatorArn.ValueEquals(other.EvaluatorArn)
            && EvaluatorId.ValueEquals(other.EvaluatorId)
            && EvaluatorName.ValueEquals(other.EvaluatorName)
            && EvaluationDimensionName.ValueEquals(other.EvaluationDimensionName)
            && Explanation.ValueEquals(other.Explanation)
            && Context.ValueEquals(other.Context)
            && Value.ValueEquals(other.Value)
            && Label.ValueEquals(other.Label)
            && TokenUsage.ValueEquals(other.TokenUsage)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && IgnoredReferenceInputFields.ValueEquals(other.IgnoredReferenceInputFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvaluatorArn);
        hash.AddValue(EvaluatorId);
        hash.AddValue(EvaluatorName);
        hash.AddValue(EvaluationDimensionName);
        hash.AddValue(Explanation);
        hash.AddValue(Context);
        hash.AddValue(Value);
        hash.AddValue(Label);
        hash.AddValue(TokenUsage);
        hash.AddValue(ErrorMessage);
        hash.AddValue(ErrorCode);
        hash.AddValue(IgnoredReferenceInputFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
