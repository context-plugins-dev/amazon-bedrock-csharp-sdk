using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the ListPaymentInstruments operation.
/// </summary>
public sealed record ListPaymentInstrumentsRequest
{
    /// <summary>
    /// The user ID associated with the payment instruments.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    /// <summary>
    /// The agent name associated with this request, used for observability.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsAgentName { get; init; }

    public PaymentsListPaymentInstrumentsRequest? Body { get; init; }
}
