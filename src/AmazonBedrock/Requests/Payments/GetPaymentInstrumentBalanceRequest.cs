using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the GetPaymentInstrumentBalance operation.
/// </summary>
public sealed record GetPaymentInstrumentBalanceRequest
{
    /// <summary>
    /// The user ID associated with this payment instrument.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsGetPaymentInstrumentBalanceRequest? Body { get; init; }
}
