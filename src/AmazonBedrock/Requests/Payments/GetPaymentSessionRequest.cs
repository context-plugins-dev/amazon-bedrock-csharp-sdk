using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the GetPaymentSession operation.
/// </summary>
public sealed record GetPaymentSessionRequest
{
    /// <summary>
    /// The user ID associated with this payment session.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsGetPaymentSessionRequest? Body { get; init; }
}
