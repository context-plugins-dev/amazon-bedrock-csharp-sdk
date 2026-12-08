namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the DeleteSession operation.
/// </summary>
public sealed record DeleteSessionRequest
{
    /// <summary>
    /// The unique identifier for the session to be deleted. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }
}
