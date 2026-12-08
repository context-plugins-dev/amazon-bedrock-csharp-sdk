using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the InvokeInlineAgent operation.
/// </summary>
public sealed record InvokeInlineAgentRequest
{
    /// <summary>
    /// The unique identifier of the session. Use the same value across requests to continue the same conversation.
    /// </summary>
    public required string SessionId { get; init; }

    public AgentsRequestInvokeInlineAgent? Body { get; init; }
}
