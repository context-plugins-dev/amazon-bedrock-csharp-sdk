namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the GetCodeInterpreterSession operation.
/// </summary>
public sealed record GetCodeInterpreterSessionRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter associated with the session.
    /// </summary>
    public required string CodeInterpreterIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the code interpreter session to retrieve.
    /// </summary>
    public required string SessionId { get; init; }
}
