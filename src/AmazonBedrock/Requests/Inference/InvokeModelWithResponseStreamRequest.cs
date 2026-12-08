using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Inference;

/// <summary>
/// The inputs of the InvokeModelWithResponseStream operation.
/// </summary>
public sealed record InvokeModelWithResponseStreamRequest
{
    /// <summary>
    /// The unique identifier of the model to invoke to run inference. The modelId to provide depends on the type of model or throughput that you use: If you use a base model, specify the model ID or its ARN. For a list of model IDs for base models, see Amazon Bedrock base model IDs (on-demand throughput) in the Amazon Bedrock User Guide. If you use an inference profile, specify the inference profile ID or its ARN. For a list of inference profile IDs, see Supported Regions and models for cross-region inference in the Amazon Bedrock User Guide. If you use a provisioned model, specify the ARN of the Pro
    /// </summary>
    public required string ModelId { get; init; }

    /// <summary>
    /// The desired MIME type of the inference body in the response. The default value is application/json.
    /// </summary>
    public string? XAmznBedrockAccept { get; init; }

    /// <summary>
    /// Specifies whether to enable or disable the Bedrock trace. If enabled, you can see the full Bedrock trace.
    /// </summary>
    public XAmznBedrockTrace? XAmznBedrockTrace { get; init; }

    /// <summary>
    /// The unique identifier of the guardrail that you want to use. If you don't provide a value, no guardrail is applied to the invocation. An error is thrown in the following situations. You don't provide a guardrail identifier but you specify the amazon-bedrock-guardrailConfig field in the request body. You enable the guardrail but the contentType isn't application/json. You provide a guardrail identifier, but guardrailVersion isn't specified.
    /// </summary>
    public string? XAmznBedrockGuardrailIdentifier { get; init; }

    /// <summary>
    /// The version number for the guardrail. The value can also be DRAFT.
    /// </summary>
    public string? XAmznBedrockGuardrailVersion { get; init; }

    /// <summary>
    /// Model performance settings for the request.
    /// </summary>
    public XAmznBedrockPerformanceConfigLatency? XAmznBedrockPerformanceConfigLatency { get; init; }

    /// <summary>
    /// Specifies the processing tier type used for serving the request.
    /// </summary>
    public XAmznBedrockServiceTier? XAmznBedrockServiceTier { get; init; }

    /// <summary>
    /// Key-value pairs that you can use to filter invocation logs.
    /// </summary>
    public string? XAmznBedrockRequestMetadata { get; init; }

    public string? Body { get; init; }
}
