using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Events;

/// <summary>
/// The inputs of the ListFlowExecutionEvents operation.
/// </summary>
public sealed record ListFlowExecutionEventsRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias used for the execution.
    /// </summary>
    public required string FlowAliasIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow execution.
    /// </summary>
    public required string ExecutionIdentifier { get; init; }

    /// <summary>
    /// The type of events to retrieve. Specify Node for node-level events or Flow for flow-level events.
    /// </summary>
    public required EventType EventType { get; init; }

    /// <summary>
    /// The maximum number of events to return in a single response. If more events exist than the specified maxResults value, a token is included in the response so that the remaining results can be retrieved.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next set of results. This value is returned in the response if more results are available.
    /// </summary>
    public string? NextToken { get; init; }
}
