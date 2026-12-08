using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailContentFilter
{
    /// <summary>
    /// The harmful category that the content filter is applied to.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeSexual Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The strength of the content filter to apply to prompts. As you increase the filter strength, the likelihood of filtering harmful content increases and the probability of seeing harmful content in your application reduces.
    /// </summary>
    [JsonPropertyName("inputStrength")]
    public required InputStrength InputStrength
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The strength of the content filter to apply to model responses. As you increase the filter strength, the likelihood of filtering harmful content increases and the probability of seeing harmful content in your application reduces.
    /// </summary>
    [JsonPropertyName("outputStrength")]
    public required OutputStrength OutputStrength
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input modalities selected for the guardrail content filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputModalities")]
    public IReadOnlyList<InputModalityAmazonBedrockGuardrailsApi>? InputModalities { get; init; }

    /// <summary>
    /// The output modalities selected for the guardrail content filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputModalities")]
    public IReadOnlyList<OutputModalityAmazonBedrockGuardrailsApi>? OutputModalities { get; init; }

    /// <summary>
    /// The action to take when harmful content is detected in the input. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputAction")]
    public InputAction? InputAction { get; init; }

    /// <summary>
    /// The action to take when harmful content is detected in the output. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputAction")]
    public OutputAction? OutputAction { get; init; }

    /// <summary>
    /// Indicates whether guardrail evaluation is enabled on the input. When disabled, you aren't charged for the evaluation. The evaluation doesn't appear in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputEnabled")]
    public bool? InputEnabled { get; init; }

    /// <summary>
    /// Indicates whether guardrail evaluation is enabled on the output. When disabled, you aren't charged for the evaluation. The evaluation doesn't appear in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputEnabled")]
    public bool? OutputEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailContentFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && InputStrength.ValueEquals(other.InputStrength)
            && OutputStrength.ValueEquals(other.OutputStrength)
            && InputModalities.ValueEquals(other.InputModalities)
            && OutputModalities.ValueEquals(other.OutputModalities)
            && InputAction.ValueEquals(other.InputAction)
            && OutputAction.ValueEquals(other.OutputAction)
            && InputEnabled.ValueEquals(other.InputEnabled)
            && OutputEnabled.ValueEquals(other.OutputEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(InputStrength);
        hash.AddValue(OutputStrength);
        hash.AddValue(InputModalities);
        hash.AddValue(OutputModalities);
        hash.AddValue(InputAction);
        hash.AddValue(OutputAction);
        hash.AddValue(InputEnabled);
        hash.AddValue(OutputEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
