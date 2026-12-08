using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeAgentRuntimeCommand operation.
/// </summary>
public sealed record InvokeAgentRuntimeCommandRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent runtime on which to execute the command. This identifies the specific agent runtime environment where the command will run.
    /// </summary>
    public required string AgentRuntimeArn { get; init; }

    /// <summary>
    /// The qualifier to use for the agent runtime. This is an endpoint name that points to a specific version. If not specified, Amazon Bedrock AgentCore uses the default endpoint of the agent runtime.
    /// </summary>
    public string? Qualifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services account for the agent runtime resource. This parameter is required when you specify an agent ID instead of the full ARN for agentRuntimeArn.
    /// </summary>
    public string? AccountId { get; init; }

    /// <summary>
    /// The desired MIME type for the response from the agent runtime command. This tells the agent runtime what format to use for the response data. Common values include application/json for JSON data.
    /// </summary>
    public string? Accept { get; init; }

    /// <summary>
    /// The unique identifier of the runtime session in which to execute the command. This session ID is used to maintain state and context across multiple command invocations.
    /// </summary>
    public string? XAmznBedrockAgentCoreRuntimeSessionId { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    /// <summary>
    /// The trace state information for distributed tracing.
    /// </summary>
    public string? Tracestate { get; init; }

    /// <summary>
    /// Additional context information for distributed tracing.
    /// </summary>
    public string? Baggage { get; init; }

    public InvokeAgentRuntimeCommandRequestBody? Body { get; init; }
}
