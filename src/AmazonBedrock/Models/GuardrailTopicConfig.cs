using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailTopicConfig
{
    /// <summary>
    /// The name of the topic to deny.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A definition of the topic to deny.
    /// </summary>
    [JsonPropertyName("definition")]
    public required string Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of prompts, each of which is an example of a prompt that can be categorized as belonging to the topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("examples")]
    public IReadOnlyList<string>? Examples { get; init; }

    /// <summary>
    /// Specifies to deny the topic.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "DENY";

    /// <summary>
    /// Specifies the action to take when harmful content is detected in the input. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputAction")]
    public InputActionVariantFqjxns? InputAction { get; init; }

    /// <summary>
    /// Specifies the action to take when harmful content is detected in the output. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputAction")]
    public OutputActionVariantXgedal? OutputAction { get; init; }

    /// <summary>
    /// Specifies whether to enable guardrail evaluation on the input. When disabled, you aren't charged for the evaluation. The evaluation doesn't appear in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputEnabled")]
    public bool? InputEnabled { get; init; }

    /// <summary>
    /// Specifies whether to enable guardrail evaluation on the output. When disabled, you aren't charged for the evaluation. The evaluation doesn't appear in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputEnabled")]
    public bool? OutputEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailTopicConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Definition.ValueEquals(other.Definition)
            && Examples.ValueEquals(other.Examples)
            && Type.ValueEquals(other.Type)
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
        hash.AddValue(Name);
        hash.AddValue(Definition);
        hash.AddValue(Examples);
        hash.AddValue(Type);
        hash.AddValue(InputAction);
        hash.AddValue(OutputAction);
        hash.AddValue(InputEnabled);
        hash.AddValue(OutputEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
