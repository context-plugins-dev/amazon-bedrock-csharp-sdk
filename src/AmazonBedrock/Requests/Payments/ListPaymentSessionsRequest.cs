using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the ListPaymentSessions operation.
/// </summary>
public sealed record ListPaymentSessionsRequest
{
    /// <summary>
    /// The user ID associated with the payment sessions.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsListPaymentSessionsRequest? Body { get; init; }
}
