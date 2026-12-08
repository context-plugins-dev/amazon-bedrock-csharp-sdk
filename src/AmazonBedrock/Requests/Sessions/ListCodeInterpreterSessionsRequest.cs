using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the ListCodeInterpreterSessions operation.
/// </summary>
public sealed record ListCodeInterpreterSessionsRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter to list sessions for. If specified, only sessions for this code interpreter are returned. If not specified, sessions for all code interpreters are returned.
    /// </summary>
    public required string CodeInterpreterIdentifier { get; init; }

    public CodeInterpretersSessionsListRequest? Body { get; init; }
}
