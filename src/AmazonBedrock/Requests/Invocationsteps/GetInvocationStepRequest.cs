using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Invocationsteps;

/// <summary>
/// The inputs of the GetInvocationStep operation.
/// </summary>
public sealed record GetInvocationStepRequest
{
    /// <summary>
    /// The unique identifier (in UUID format) for the specific invocation step to retrieve.
    /// </summary>
    public required string InvocationStepId { get; init; }

    /// <summary>
    /// The unique identifier for the invocation step's associated session. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }

    public SessionsInvocationStepsRequestGetInvocationStep? Body { get; init; }
}
