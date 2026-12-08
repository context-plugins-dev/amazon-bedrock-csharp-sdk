using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelConverseStreamRequest
{
    /// <summary>
    /// The messages that you want to send to the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messages")]
    public IReadOnlyList<Message>? Messages { get; init; }

    /// <summary>
    /// A prompt that provides instructions or context to the model about the task it should perform, or the persona it should adopt during the conversation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("system")]
    public IReadOnlyList<SystemContentBlock>? System { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfig")]
    public BedrockRuntimeInferenceConfiguration? InferenceConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolConfig")]
    public ToolConfiguration? ToolConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailConfig")]
    public GuardrailStreamConfiguration? GuardrailConfig { get; init; }

    /// <summary>
    /// Additional inference parameters that the model supports, beyond the base set of inference parameters that Converse and ConverseStream support in the inferenceConfig field. For more information, see Model parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains a map of variables in a prompt from Prompt management to objects containing the values to fill in for them when running model invocation. This field is ignored if you don't specify a prompt resource in the modelId field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptVariables")]
    public IReadOnlyDictionary<string, PromptVariableValues>? PromptVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Additional model parameters field paths to return in the response. Converse and ConverseStream return the requested fields as a JSON Pointer object in the additionalModelResponseFields field. The following is example JSON for additionalModelResponseFieldPaths. [ "/stop_sequence" ] For information about the JSON Pointer syntax, see the Internet Engineering Task Force (IETF) documentation. Converse and ConverseStream reject an empty JSON Pointer or incorrectly structured JSON Pointer with a 400 error code. if the JSON Pointer is valid, but the requested field is not in the model response, it is
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelResponseFieldPaths")]
    public IReadOnlyList<string>? AdditionalModelResponseFieldPaths { get; init; }

    /// <summary>
    /// Key-value pairs that you can use to filter invocation logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestMetadata")]
    public IReadOnlyDictionary<string, string>? RequestMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceConfig")]
    public BedrockRuntimePerformanceConfiguration? PerformanceConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceTier")]
    public ServiceTier? ServiceTier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public OutputConfig? OutputConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelConverseStreamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && System.ValueEquals(other.System)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && ToolConfig.ValueEquals(other.ToolConfig)
            && GuardrailConfig.ValueEquals(other.GuardrailConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && PromptVariables.ValueEquals(other.PromptVariables)
            && AdditionalModelResponseFieldPaths.ValueEquals(other.AdditionalModelResponseFieldPaths)
            && RequestMetadata.ValueEquals(other.RequestMetadata)
            && PerformanceConfig.ValueEquals(other.PerformanceConfig)
            && ServiceTier.ValueEquals(other.ServiceTier)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(System);
        hash.AddValue(InferenceConfig);
        hash.AddValue(ToolConfig);
        hash.AddValue(GuardrailConfig);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(PromptVariables);
        hash.AddValue(AdditionalModelResponseFieldPaths);
        hash.AddValue(RequestMetadata);
        hash.AddValue(PerformanceConfig);
        hash.AddValue(ServiceTier);
        hash.AddValue(OutputConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
