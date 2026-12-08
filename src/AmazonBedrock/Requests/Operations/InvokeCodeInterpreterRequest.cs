using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeCodeInterpreter operation.
/// </summary>
public sealed record InvokeCodeInterpreterRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter associated with the session. This must match the identifier used when creating the session with StartCodeInterpreterSession.
    /// </summary>
    public required string CodeInterpreterIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the code interpreter session to use. This must be an active session created with StartCodeInterpreterSession. If the session has expired or been stopped, the request will fail.
    /// </summary>
    public string? XAmznCodeInterpreterSessionId { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    public CodeInterpretersToolsInvokeRequest? Body { get; init; }
}
