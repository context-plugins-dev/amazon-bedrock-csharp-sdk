using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailChecksSensitiveInformationResultEntry
{
    /// <summary>
    /// The PII entity type that was detected.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeGuardrailChecksSensitiveInformationResultEntry Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The confidence score for the detection, ranging from 0.0 to 1.0. Higher values indicate greater confidence.
    /// </summary>
    [JsonPropertyName("confidenceScore")]
    public required double ConfidenceScore { get; init; }

    /// <summary>
    /// The start character offset of the detected entity within the content block.
    /// </summary>
    [JsonPropertyName("beginOffset")]
    public required int BeginOffset { get; init; }

    /// <summary>
    /// The end character offset of the detected entity within the content block.
    /// </summary>
    [JsonPropertyName("endOffset")]
    public required int EndOffset { get; init; }

    /// <summary>
    /// The zero-based index of the message in the input messages array where the entity was detected.
    /// </summary>
    [JsonPropertyName("messageIndex")]
    public required int MessageIndex { get; init; }

    /// <summary>
    /// The zero-based index of the content block within the message where the entity was detected.
    /// </summary>
    [JsonPropertyName("contentIndex")]
    public required int ContentIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
