using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the DeletePaymentSession operation.
/// </summary>
public sealed record DeletePaymentSessionRequest
{
    /// <summary>
    /// The user ID making the delete request. Must match the session's userId.
    /// </summary>
    public string? XAmznBedrockAgentCorePaymentsUserId { get; init; }

    public PaymentsDeletePaymentSessionRequest? Body { get; init; }
}
