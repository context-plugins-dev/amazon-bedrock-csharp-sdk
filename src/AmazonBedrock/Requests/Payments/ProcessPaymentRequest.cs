using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the ProcessPayment operation.
/// </summary>
public sealed record ProcessPaymentRequest
{
    /// <summary>
    /// The user ID associated with this payment.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsProcessPaymentRequest? Body { get; init; }
}
