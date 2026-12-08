using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Invocationsteps;

/// <summary>
/// The inputs of the ListInvocationSteps operation.
/// </summary>
public sealed record ListInvocationStepsRequest
{
    /// <summary>
    /// The unique identifier for the session associated with the invocation steps. You can specify either the session's sessionId or its Amazon Resource Name (ARN).
    /// </summary>
    public required string SessionIdentifier { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    public SessionsInvocationStepsRequestListInvocationSteps? Body { get; init; }
}
