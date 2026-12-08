using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the UpdateSession operation.
/// </summary>
public sealed record UpdateSessionRequest
{
    /// <summary>
    /// The unique identifier of the session to modify. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }

    public SessionsRequestUpdateSession? Body { get; init; }
}
