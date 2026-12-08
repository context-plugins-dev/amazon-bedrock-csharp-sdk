using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the DeletePaymentInstrument operation.
/// </summary>
public sealed record DeletePaymentInstrumentRequest
{
    /// <summary>
    /// The user ID making the delete request. Must match the instrument's userId.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    public PaymentsDeletePaymentInstrumentRequest? Body { get; init; }
}
