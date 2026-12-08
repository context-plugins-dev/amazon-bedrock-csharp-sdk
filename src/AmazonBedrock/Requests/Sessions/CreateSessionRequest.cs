using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the CreateSession operation.
/// </summary>
public sealed record CreateSessionRequest
{
    public SessionsRequest? Body { get; init; }
}
