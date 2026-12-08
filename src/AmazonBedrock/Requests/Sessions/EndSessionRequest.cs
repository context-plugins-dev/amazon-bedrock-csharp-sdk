namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the EndSession operation.
/// </summary>
public sealed record EndSessionRequest
{
    /// <summary>
    /// The unique identifier for the session to end. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }
}
