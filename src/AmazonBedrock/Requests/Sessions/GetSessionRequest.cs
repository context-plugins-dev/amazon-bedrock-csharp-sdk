namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the GetSession operation.
/// </summary>
public sealed record GetSessionRequest
{
    /// <summary>
    /// A unique identifier for the session to retrieve. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }
}
