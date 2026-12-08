using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the InvokeHarness operation.
/// </summary>
public sealed record InvokeHarnessRequest
{
    /// <summary>
    /// The ARN of the harness to invoke.
    /// </summary>
    public required string HarnessArn { get; init; }

    /// <summary>
    /// The endpoint name to invoke. If omitted, the DEFAULT endpoint is used.
    /// </summary>
    public string? Qualifier { get; init; }

    /// <summary>
    /// The session ID for the invocation. Use the same session ID across requests to continue a conversation.
    /// </summary>
    public required string XAmznBedrockAgentCoreRuntimeSessionId { get; init; }

    /// <summary>
    /// An identifier for the end user making the request. This value is passed through to the runtime container.
    /// </summary>
    public string? XAmznBedrockAgentCoreRuntimeUserId { get; init; }

    /// <summary>
    /// W3C trace context parent header containing version, trace ID, parent span ID, and trace flags.
    /// </summary>
    public string? Traceparent { get; init; }

    /// <summary>
    /// W3C trace context state header for vendor-specific trace information.
    /// </summary>
    public string? Tracestate { get; init; }

    /// <summary>
    /// Trace ID for maintaining observability through the operation.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// W3C Baggage header for user-defined context propagation. Format: key1=value1,key2=value2
    /// </summary>
    public string? Baggage { get; init; }

    public HarnessesInvokeRequest? Body { get; init; }
}
