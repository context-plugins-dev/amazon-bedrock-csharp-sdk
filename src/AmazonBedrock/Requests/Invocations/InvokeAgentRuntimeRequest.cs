namespace AmazonBedrock.Requests.Invocations;

/// <summary>
/// The inputs of the InvokeAgentRuntime operation.
/// </summary>
public sealed record InvokeAgentRuntimeRequest
{
    /// <summary>
    /// The identifier of the agent runtime to invoke. You can specify either the full Amazon Web Services Resource Name (ARN) or the agent ID. If you use the agent ID, you must also provide the accountId query parameter.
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
    /// The desired MIME type for the response from the agent runtime. This tells the agent runtime what format to use for the response data. Common values include application/json for JSON data.
    /// </summary>
    public string? Accept { get; init; }

    /// <summary>
    /// The identifier of the MCP session.
    /// </summary>
    public string? McpSessionId { get; init; }

    /// <summary>
    /// The identifier of the runtime session.
    /// </summary>
    public string? XAmznBedrockAgentCoreRuntimeSessionId { get; init; }

    /// <summary>
    /// The version of the MCP protocol being used.
    /// </summary>
    public string? McpProtocolVersion { get; init; }

    /// <summary>
    /// The MCP method being invoked. For example, tools/call, resources/read, or prompts/get.
    /// </summary>
    public string? McpMethod { get; init; }

    /// <summary>
    /// The name of the MCP resource, tool, or prompt being accessed. The value depends on the method: tools/call – The tool name. resources/read – The resource URI. prompts/get – The prompt name.
    /// </summary>
    public string? McpName { get; init; }

    /// <summary>
    /// The identifier of the runtime user.
    /// </summary>
    public string? XAmznBedrockAgentCoreRuntimeUserId { get; init; }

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

    public string? Body { get; init; }
}
