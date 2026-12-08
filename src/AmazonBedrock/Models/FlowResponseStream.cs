using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FlowResponseStream
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowOutputEvent")]
    public FlowOutputEvent? FlowOutputEvent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowCompletionEvent")]
    public FlowCompletionEvent? FlowCompletionEvent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowTraceEvent")]
    public FlowTraceEvent? FlowTraceEvent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internalServerException")]
    public BedrockAgentRuntimeInternalServerException? InternalServerException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationException")]
    public ValidationExceptionModel? ValidationException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceNotFoundException")]
    public ResourceNotFoundException? ResourceNotFoundException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceQuotaExceededException")]
    public ServiceQuotaExceededException? ServiceQuotaExceededException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throttlingException")]
    public ThrottlingException? ThrottlingException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessDeniedException")]
    public AccessDeniedException? AccessDeniedException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conflictException")]
    public ConflictException? ConflictException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependencyFailedException")]
    public DependencyFailedException? DependencyFailedException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("badGatewayException")]
    public BadGatewayException? BadGatewayException { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowMultiTurnInputRequestEvent")]
    public FlowMultiTurnInputRequestEvent? FlowMultiTurnInputRequestEvent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
