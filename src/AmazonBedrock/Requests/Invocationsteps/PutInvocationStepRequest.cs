using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Invocationsteps;

/// <summary>
/// The inputs of the PutInvocationStep operation.
/// </summary>
public sealed record PutInvocationStepRequest
{
    /// <summary>
    /// The unique identifier for the session to add the invocation step to. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }

    public SessionsInvocationStepsRequest? Body { get; init; }
}
