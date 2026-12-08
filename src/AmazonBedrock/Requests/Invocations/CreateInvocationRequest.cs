using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Invocations;

/// <summary>
/// The inputs of the CreateInvocation operation.
/// </summary>
public sealed record CreateInvocationRequest
{
    /// <summary>
    /// The unique identifier for the associated session for the invocation. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }

    public SessionsInvocationsRequest? Body { get; init; }
}
