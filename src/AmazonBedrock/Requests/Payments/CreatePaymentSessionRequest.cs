using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the CreatePaymentSession operation.
/// </summary>
public sealed record CreatePaymentSessionRequest
{
    /// <summary>
    /// The user ID associated with this payment session.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsCreatePaymentSessionRequest? Body { get; init; }
}
